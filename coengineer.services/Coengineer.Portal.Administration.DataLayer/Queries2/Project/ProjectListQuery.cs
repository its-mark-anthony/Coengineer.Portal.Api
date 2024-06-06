using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectListQuery :
        IDbQuery2<ProjectDetailsDto, ProjectListCriteria>
    { }

    public class ProjectListQuery(AdministrationDbContext dbContext) :
        DbQueryBase2<ProjectDetailsDto, ProjectListCriteria>(dbContext),
        IProjectListQuery
    {
        protected override IQueryable<ProjectDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var users = context.Users
                .AsNoTracking()
                .ToList();

            var clients = context.Clients
                .AsNoTracking()
                .ToList();
            if (!string.IsNullOrWhiteSpace(_criteria.CompanyName))
                _criteria.ClientId = clients
                    .FirstOrDefault(company => company.Name.Contains(_criteria.CompanyName))?.Id;

            var projectUserFavorites = context.ProjectUserFavorites.AsNoTracking()
                .Where(entity => entity.UserId == UserContext.UserId)
                .Select(entity => entity.ProjectId)
                .ToList();

            var approvalPaths = context.ApprovalPaths
                .AsNoTracking()
                .ToList();

            var pOClientEngagements = context.ProjectClientEngagementPurchaseOrders
                .AsNoTracking()
                .Include(entity => entity.ClientEngagement)
                .ToList();

            var projectResources = context.ProjectResources
                .AsNoTracking()
                .Select(r => new ProjectResource
                {
                    Id = r.Id,
                    ProjectId = r.ProjectId,
                    UserId = r.UserId,
                })
                .ToList();

            var query = context.Projects.AsNoTracking()
                .Include(p => p.ProjectContacts)
                .ConditionalInclude(() => !(_criteria.IsListingOnly.HasValue && _criteria.IsListingOnly.Value),
                    project => project.Budgets, budget => budget.Task, task => task.TimesheetEntries)
                .Include(project => project.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.ApprovalPath)

                // Filter by Tenants
                .Where(p => p.TenantId == UserContext.TenantId)
                // Filter by Company
                .ConditionalWhere(() => !_criteria.ShowAllByTenant,
                    p => p.CompanyId == UserContext.CompanyId)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    project => project.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    project => _criteria.Ids.Contains(project.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description) ||
                    !string.IsNullOrWhiteSpace(_criteria.Code),
                    (_criteria.Name, project => project.Name),
                    (_criteria.Description, project => project.Description),
                    (_criteria.Code, project => project.Code))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.CompanyName),
                    project => project.Name.Contains(_criteria.CompanyName))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    project => _criteria.Statuses.Contains(project.Status))
                .ConditionalWhere(() => _criteria.ShowNotClosedProject.HasValue,
                    project => _criteria.ShowNotClosedProject.Value ?
                    project.Status != ProjectStatus.Closed : project.Status == ProjectStatus.Closed)
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    project => project.StartDate >= _criteria.StartDate)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    project => project.EndDate <= _criteria.EndDate)
                .ConditionalWhere(() => _criteria.ClientId.HasValue,
                    project => project.CompanyId == _criteria.ClientId.Value)
                .ConditionalWhere(() => !_criteria.ShowAllProjects,
                    project => GetProjectsIdByUserId(UserContext.UserId).Contains(project.Id))
                .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                    project => GetProjectIdsByTask(_criteria.TaskIds).Contains(project.Id));

            // Create the tree structure of the budgets obtained
            var budgetsTreeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                budget => ProjectBudgetMapping.MapToProjectBudgetDto(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            // Filter by favorites of user logged in
            var favorites = context.ProjectUserFavorites.AsNoTracking()
                .Where(entity => entity.UserId == UserContext.UserId)
                .Select(entity => entity.ProjectId);

            if (_criteria.IsListingOnly.HasValue &&
                _criteria.IsListingOnly.Value &&
                !favorites.IsNullOrEmpty())
            {
                query = query
                    .OrderBy(entity => favorites.Contains(entity.Id) ? false : true)
                    .ThenBy(entity => entity.Status)
                    .ThenBy(entity => entity.Name);
            }
            else
            {
                query = query
                    .OrderBy(entity => entity.Status)
                    .ThenBy(entity => entity.Name);
            }

            return query
                .ApplySorting(_criteria.Sorting)
                .Select(project => ProjectMapping.MapToProjectDetailsDto(
                    project,
                    clients,
                    users,
                    budgetsTreeBuilder,
                    projectUserFavorites,
                    approvalPaths,
                    pOClientEngagements,
                    projectResources))
                .AsQueryable();
        }

        private IQueryable<Guid> GetProjectIdsByTask(IEnumerable<Guid> taskIds)
        {
            var context = (DbContext as AdministrationDbContext);
            return context.ProjectTasks
                .AsNoTracking()
                .WherePropertyExists(taskIds,
                    (source => source.Id, targetId => targetId))
                .Select(task => task.ProjectId)
                .Distinct();
        }

        private IQueryable<Guid> GetProjectsIdByUserId(Guid userId)
        {
            var context = (DbContext as AdministrationDbContext);
            return context.ProjectResources
                        .Where(resource => resource.UserId.Equals(userId))
                        .Select(resource => resource.ProjectId);
        }
    }

    public class ProjectListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public IEnumerable<ProjectStatus> Statuses { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public Guid? ClientId { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public string CompanyName { get; set; }

        public bool? ShowNotClosedProject { get; set; } // Used of lookup

        public bool? IsListingOnly { get; set; }

        public bool ShowAllProjects { get; set; }

        public bool ShowAllByTenant { get; set; }
    }
}
