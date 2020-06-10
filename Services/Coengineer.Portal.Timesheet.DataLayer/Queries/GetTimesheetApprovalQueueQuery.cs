using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalQueueQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly ApproverInfoDto _payload;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetApprovalQueueQuery(TimesheetsDbContext context, ApproverInfoDto payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.Timesheets
                    .Where(timesheet => _payload.UserIds.Contains(timesheet.UserId)
                        && timesheet.ApprovalSequenceNumber == _payload.ApprovalOrderNumber);

                TotalCount = query.Count();

                return query;
            });
        }
    }
}
