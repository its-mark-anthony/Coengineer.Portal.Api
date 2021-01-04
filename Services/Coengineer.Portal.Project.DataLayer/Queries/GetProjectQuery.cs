using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetProjectQuery : DbQueryBase<Project>
    {
        private readonly ProjectsCriteria _criteria;
        private readonly ProjectDbContext _context;

        public GetProjectQuery(ProjectDbContext context, ProjectsCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected override async Task<Project> PerformQueryAsync()
        {
            var project = await _context.Projects
                .Include(project => project.Tasks)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    project => project.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Name),
                    project => project.Name.Equals(_criteria.Name))
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (project == null) return project;

            project.Tasks = LoadTasks(project.Tasks);

            return project;
        }

        // TODO: Remove this once LoadTreeEntity() is completed
        private IEnumerable<Task> LoadTasks(IEnumerable<Task> tasks)
        {
            var treeTasks = tasks
                .AsQueryable()
                .ToOrderedHashset(task => task.DisplayOrder)
                .AsQueryable();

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
