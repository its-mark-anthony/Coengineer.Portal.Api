using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffApprovalStatisticsQuery
    {
        private readonly TimeoffDbContext _context;
        private readonly Guid _approverId;
        private readonly DbRequest<TimeoffsCriteria> _request;
        private readonly ApprovalPathSummaryListDto _summaryList;

        public GetTimeoffApprovalStatisticsQuery(
            TimeoffDbContext context,
            Guid approverId,
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto summaryList)
        {
            _context = context;
            _approverId = approverId;
            _request = request;
            _summaryList = summaryList;
        }

        public async Task<TimeoffStatisticsDto> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var statistics = new TimeoffStatisticsDto();

                var timeoffs = _context.Timeoffs
                    .ApplyFiltering(_request.QueryCriteria)
                    .Include(timeoff => timeoff.TimeoffApprovalHistories);

                statistics.Approvals = timeoffs
                    .Count(timeoff => timeoff.TimeoffApprovalHistories
                        .Any(history => history.ApproverId == _approverId && history.Status == ApprovalStatus.Approved));
                statistics.Rejections = timeoffs
                    .Count(timeoff => timeoff.TimeoffApprovalHistories
                        .Any(history => history.ApproverId == _approverId && history.Status == ApprovalStatus.Rejected));

                return statistics;
            });
        }
    }
}
