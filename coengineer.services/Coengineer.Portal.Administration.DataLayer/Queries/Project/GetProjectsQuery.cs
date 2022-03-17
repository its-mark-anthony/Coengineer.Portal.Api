using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProjectsQuery : DbQueryBase<Project, ProjectsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetProjectsQuery(
            AdministrationDbContext context,
            Request<ProjectsCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {
            // Gets all project ids associated for each taskids
            var projectIds = new List<Guid>();
            if (!Criteria.TaskIds.IsNullOrEmpty())
            {
                projectIds = await GetProjectIdsByTask(Criteria.TaskIds.ToList());
            }

            // Note: Project Id exist on each Task, therefore all task related to the Project is obtained.
            // Use the BuildAndSortChildTasks function to build the tree structure level of Task
            var query = _context.Projects
                .Include(task => task.Tasks)
                //.ConditionalInclude(() => Criteria.IncludeDurationMonths,
                //    project => project.DurationMonths)
                //.ConditionalInclude(() => Criteria.IncludeBudgets, 
                //    project => project.Budgets,
                //    budget => budget.BudgetEntries,
                //    entry => entry.BudgetEntryForecast)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    project => project.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    project => Criteria.Ids.Contains(project.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Name),
                    project => project.Name.Contains(Criteria.Name))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Code),
                    project => project.Code.Contains(Criteria.Code))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Description),
                    project => project.Description.Contains(Criteria.Description))
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    project => Criteria.Statuses.Contains(project.Status))
                .ConditionalWhere(() => Criteria.StartDate.HasValue,
                    project => project.StartDate >= Criteria.StartDate)
                .ConditionalWhere(() => Criteria.EndDate.HasValue,
                    project => project.EndDate <= Criteria.EndDate)
                .ConditionalWhere(() => Criteria.CompanyId.HasValue,
                    project => project.CompanyId == Criteria.CompanyId.Value)

                .WherePropertyExists(projectIds,
                    (source => source.Id, target => target))

                .IncludeOrderByCollection(
                    new OrderByCollection<Project>(
                        SortOrder.Ascending,
                        entity => entity.Name));

            //if (Criteria.IncludeDurationMonths)
            //{
            //    query = query.IncludeOrderByCollection(
            //        new OrderByCollection<Project>(
            //            SortOrder.Ascending,
            //            project => project.DurationMonths,
            //            duration => duration.CreatedOn));
            //}

            return await Task.Run(() => query.AsQueryable());
        }

        private async Task<List<Guid>> GetProjectIdsByTask(List<Guid> taskIds)
        {
            var allProjectIds = new List<Guid>();
            var tasks = await _context.ProjectTasks
                .WherePropertyExists(taskIds,
                    (source => source.Id, targetId => targetId))
                .ToListAsync();

            allProjectIds.AddRange(tasks.Select(record => record.ProjectId).ToList());
            
            var distinctProjectIds = allProjectIds.Distinct();
            return distinctProjectIds.ToList();
        }
    }
}
