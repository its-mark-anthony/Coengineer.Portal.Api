using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectListQuery :
        IDbQuery2<ProjectDetailsDto, ProjectListCriteria>
    { }

    public class ProjectListQuery :
        DbQueryBase2<ProjectDetailsDto, ProjectListCriteria>,
        IProjectListQuery
    {
        private readonly IMapper _mapper;

        public ProjectListQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<ProjectDetailsDto> BuildQuery()
        {
            // Gets all project ids associated for each taskids
            var projectIds = new List<Guid>();
            if (!_criteria.TaskIds.IsNullOrEmpty())
            {
                projectIds = GetProjectIdsByTask(_criteria.TaskIds.ToList());
            }

            var context = (DbContext as AdministrationDbContext);

            var projectManagers = context.ProjectManagers
                .AsNoTracking()
                .Include(managers => managers.User)
                .ToList();

            var companies = context.Companies
                .AsNoTracking()
                .ToList();
            if (!string.IsNullOrWhiteSpace(_criteria.CompanyName))
                _criteria.CompanyId = companies
                    .FirstOrDefault(company => company.Name.Contains(_criteria.CompanyName))?.Id;

            var query = context.Projects
                .AsNoTracking()
                .Include(project => project.Budgets)
                    .ThenInclude(budget => budget.Task)
                        .ThenInclude(task => task.TimesheetEntries)
                .Include(project => project.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.Module)
                .Include(project => project.EntityModuleApprovalPaths)
                    .ThenInclude(path => path.ApprovalPath)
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
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    project => project.StartDate >= _criteria.StartDate)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    project => project.EndDate <= _criteria.EndDate)
                .ConditionalWhere(() => _criteria.CompanyId.HasValue,
                    project => project.CompanyId == _criteria.CompanyId.Value)
                .WherePropertyExists(projectIds,
                    (source => source.Id, target => target));

            // Create the tree structure of the budgets obtained
            var budgetsTreeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                budget => ProjectBudgetMapping.MapToProjectBudgetDto(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            return query
                .OrderBy(entity => entity.Name)
                .Select(project => ProjectMapping.MapToProjectDetailsDto(
                    project, companies, projectManagers, budgetsTreeBuilder));
        }

        private List<Guid> GetProjectIdsByTask(List<Guid> taskIds)
        {
            var context = (DbContext as AdministrationDbContext);
            var allProjectIds = new List<Guid>();
            var tasks = context.ProjectTasks
                .AsNoTracking()
                .WherePropertyExists(taskIds,
                    (source => source.Id, targetId => targetId))
                .AsEnumerable();

            allProjectIds
                .AddRange(tasks
                    .Select(record => record.ProjectId)
                    .ToList());

            return allProjectIds
                .Distinct()
                .ToList();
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

        public Guid? CompanyId { get; set; }

        public IEnumerable<Guid> TaskIds { get; set; }

        public string CompanyName { get; set; }

        public bool IncludeDetails { get; set; }
    }
}
