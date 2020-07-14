using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetApprovalStatisticsQuery
    {
        private readonly TimesheetsDbContext _context;
        private readonly Guid _approverId;
        private readonly DbRequest _request;
        private readonly ApprovalPathSummaryListDto _summaryList;

        public GetTimesheetApprovalStatisticsQuery(
            TimesheetsDbContext context,
            Guid approverId,
            DbRequest request,
            ApprovalPathSummaryListDto summaryList)
        {
            _context = context;
            _approverId = approverId;
            _request = request;
            _summaryList = summaryList;
        }

        public async Task<TimesheetStatisticsDto> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var statistics = new TimesheetStatisticsDto();

                var timeoffs = _context.Timesheets
                    .ApplyFiltering(_request.FilterQuery)
                    .Include(timesheet => timesheet.TimesheetApprovalHistories);

                statistics.Approvals = timeoffs
                    .Count(timesheet => timesheet.TimesheetApprovalHistories
                        .Any(history => history.ApproverId == _approverId && history.Status == ApprovalStatus.Approved));
                statistics.Rejections = timeoffs
                    .Count(timesheet => timesheet.TimesheetApprovalHistories
                        .Any(history => history.ApproverId == _approverId && history.Status == ApprovalStatus.Rejected));

                return statistics;
            });
        }
    }
}
