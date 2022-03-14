using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetTimesheetTaskHoursQuery : DbQueryBase<TaskActualHours, TimesheetEntriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetTimesheetTaskHoursQuery(
            AdministrationDbContext context,
            Request<TimesheetEntriesCriteria> request)
                : base(context.UserContext, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<TaskActualHours>> PerformQueryAsync()
        {
            var entries = _context.TimesheetEntries
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entry => entry.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                    entry => Criteria.TaskIds.Contains(entry.TaskId));

            var groupped = entries
                .AsEnumerable()
                .GroupBy(entry => entry.TaskId)
                .Select(group => new TaskActualHours()
                {
                    Id = group.Key,
                    ActualHours = group.Sum(entry => entry.Hours)
                })
                .AsQueryable();

            return await Task.Run(() => groupped);
        }
    }
}
