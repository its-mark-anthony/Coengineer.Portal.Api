using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectTaskListQuery :
        IDbQuery2<ProjectTask, ProjectTaskListCriteria>
    { }

    public class ProjectTaskListQuery :
        DbQueryBase2<ProjectTask, ProjectTaskListCriteria>,
        IProjectTaskListQuery
    {
        public ProjectTaskListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProjectTask> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            // Note: Project Id exist on each Task, therefore all task related to the Project can be obtained.
            // Best to use RetrieveTaskTreeByProjectId instead of calling the GetTasksQuery directly.
            var query = context.ProjectTasks.AsNoTracking()
                .Include(task => task.ParentTask)
                .Include(task => task.TimesheetEntries)
                        .ThenInclude(entry => entry.TimesheetDaily)
                            .ThenInclude(daily => daily.Timesheet)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    task => task.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    task => task.ProjectId.Equals(_criteria.ProjectId.Value));

            return query;
        }
    }

    public class ProjectTaskListCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }
    }
}
