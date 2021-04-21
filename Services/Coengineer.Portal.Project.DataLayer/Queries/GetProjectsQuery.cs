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

            var query = _context.Projects
                .ConditionalInclude(() => Criteria.IncludeTasks,
                    project => project.Tasks)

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
                .AsNoTracking();

            if (Criteria.SortProjects)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Project>(
                            SortOrder.Ascending,
                            entity => entity.Name));
            }

            if (Criteria.IncludeTasks && Criteria.SortTasks)
            {
                query = query
                    .ToHashSet()
                    .Select(project =>
                    {
                        project.Tasks = LoadTasks(project.Tasks);
                        return project;
                    })
                    .AsQueryable();
            }

            return await System.Threading.Tasks.Task.Run(() => query);
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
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
