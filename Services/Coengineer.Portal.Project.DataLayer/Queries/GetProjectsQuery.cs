using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectsQuery : DbQueryCollectionBase<Project>
    {
        private readonly ProjectDbContext _context;
        private readonly DbRequest<ProjectsCriteria> _request;
        private readonly ProjectsCriteria _criteria;

        public GetProjectsQuery(ProjectDbContext context, DbRequest<ProjectsCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<ProjectsCriteria>();
            _criteria = _request.Criteria;
        }

        protected override async Task<IQueryable<Project>> PerformQueryAsync()
        {

            var query = _context.Projects
                    .ConditionalInclude(() => _criteria.IncludeTasks,
                        project => project.Tasks)

                    .ConditionalWhere(() => _criteria.Id.HasValue,
                        project => project.Id.Equals(_criteria.Id.Value))
                    .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                        project => _criteria.Ids.Contains(project.Id))
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Name),
                        project => project.Name.Contains(_criteria.Name))
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Code),
                        project => project.Code.Contains(_criteria.Code))
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Description),
                        project => project.Description.Contains(_criteria.Description))
                    .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                        project => _criteria.Statuses.Contains(project.Status))
                    .ConditionalWhere(() => _criteria.StartDate.HasValue,
                        project => project.StartDate >= _criteria.StartDate)
                    .ConditionalWhere(() => _criteria.EndDate.HasValue,
                        project => project.EndDate <= _criteria.EndDate)
                    .AsNoTracking();

            if (_criteria.SortProjects)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Project>(
                            SortOrder.Ascending,
                            entity => entity.DisplayOrder));
            }

            if (_criteria.IncludeTasks && _criteria.SortTasks)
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

            return await FilterEntitiesAsync(query, _request);
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTasks = tasks
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<Task>(
                        SortOrder.Ascending,
                        property => property.DisplayOrder))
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
