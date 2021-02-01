using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetTaskHoursQuery : DbQueryCollectionBase<TaskActualHours>
    {
        private readonly TimesheetDbContext _context;
        private readonly TimesheetEntriesCriteria _criteria;
        private readonly DbRequest<TimesheetEntriesCriteria> _request;

        public GetTimesheetTaskHoursQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetEntriesCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<TimesheetEntriesCriteria>();
            _criteria = _request.Criteria;
        }

        protected async override Task<IQueryable<TaskActualHours>> PerformQueryAsync()
        {
            var entries = _context.TimesheetEntries
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entry => entry.Id.Equals(_request.Criteria.Id.Value))
                .ConditionalWhere(() => !_criteria.TaskIds.IsNullOrEmpty(),
                    entry => _request.Criteria.TaskIds.Contains(entry.TaskId));

            var groupped = entries
                .AsEnumerable()
                .GroupBy(entry => entry.TaskId)
                .Select(group => new TaskActualHours()
                {
                    Id = group.Key,
                    ActualHours = group.Sum(a => a.TotalHours)
                })
                .AsQueryable();

            return await FilterEntitiesAsync(groupped, _request);
        }
    }
}
