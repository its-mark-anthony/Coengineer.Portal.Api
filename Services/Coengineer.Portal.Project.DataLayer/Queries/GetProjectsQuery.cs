using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryBase<Project, ProjectsCriteria>
    {
        private readonly ProjectDbContext _context;

        public GetProjectsQuery(
            ProjectDbContext context,
            Request<ProjectsCriteria> request)
            : base(request)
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

            // TODO: Replace Multiple Include..ThenInclude
            var query = _context.Projects
                .Include(project => project.Tasks)
                    .ThenInclude(task => task.Tasks)
                        .ThenInclude(task => task.Tasks)
                            .ThenInclude(task => task.Tasks)
                                .ThenInclude(task => task.Tasks)
                                    .ThenInclude(task => task.Tasks)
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

                .OrderBy(entity => entity.Name)
                .AsQueryable();

            query = query
                .IncludeOrderByCollection(
                    new OrderByCollection<Project>(
                        SortOrder.Ascending,
                        entity => entity.Name));

            return await System.Threading.Tasks.Task.Run(() => query.AsQueryable());
        }

        private async Task<List<Guid>> GetProjectIdsByTask(List<Guid> taskIds)
        {
            var allProjectIds = new List<Guid>();
            var tasks = await _context.Tasks
                .WherePropertyExists(taskIds,
                    (source => source.Id, targetId => targetId))
                .ToListAsync();

            // Add main task Project Ids
            var mainTaksProjectIds = tasks
                .Where(task => task.ProjectId.HasValue)
                .Select(task => task.ProjectId.Value)
                .ToList();
            allProjectIds.AddRange(mainTaksProjectIds);

            // Add sub task project ids
            var subTasks = tasks
                .Where(task => task.ProjectId == null)
                .ToList();
            foreach (var subTask in subTasks)
            {
                var subTaskProjectId = await GetProjectIdByTask(subTask.Id);
                allProjectIds.Add(subTaskProjectId);
            }

            var distinctProjectIds = allProjectIds.Distinct();
            return distinctProjectIds.ToList();
        }

        private async Task<Guid> GetProjectIdByTask(Guid taskId)
        {
            var task = await _context.Tasks
                .Where(task => task.Id == taskId)
                .FirstOrDefaultAsync();

            if (task.ProjectId.HasValue)
            {
                return task.ProjectId.Value;
            }

            return await GetProjectIdByTask(task.ParentTaskId.Value);
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private ICollection<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTasks = tasks
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<Task>(
                        SortOrder.Ascending,
                        property => property.Name))
                .AsNoTracking()
                .ToHashSet();

            foreach (var treeTask in treeTasks)
            {
                var subTasks = _context.Tasks
                    .Where(task => task.ParentTaskId == treeTask.Id)
                    .AsNoTracking();

                treeTask.Tasks = LoadTasks(subTasks);
            }

            return treeTasks;
        }
    }
}
