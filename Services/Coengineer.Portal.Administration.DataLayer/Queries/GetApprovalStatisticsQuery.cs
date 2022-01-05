using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalStatisticsQuery : DbQueryBase<ApprovalStatistics>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _approverUserId;
        private readonly ApprovalStatisticsRequestDto _request;

        public GetApprovalStatisticsQuery(
            AdministrationDbContext context,
            Guid approverUserId,
            ApprovalStatisticsRequestDto request)
            : base(context.UserContextService)
        {
            _context = context;
            _approverUserId = approverUserId;
            _request = request;
        }

        protected async override Task<IQueryable<ApprovalStatistics>> PerformQueryAsync()
        {
            var approver = _context.Approvers
                .Where(entity => entity.UserId == _approverUserId)
                .FirstOrDefault();
            if (Equals(approver, null))
            {
                return new List<ApprovalStatistics>().AsQueryable();
            }

            var queryGroups = _context.ApprovalHistories
                .Where(entity => entity.ApproverId == approver.Id
                    && entity.ModuleCode == _request.EntityType)
                .AsEnumerable()
                .GroupBy(entity => entity.EntityId);
            if (queryGroups.IsNullOrEmpty())
            {
                return new List<ApprovalStatistics>().AsQueryable();
            }

            // Create structure for the group to have a common calculation
            var structuredHistories = queryGroups
                .Where(group => group.Count() > 0)
                .Select(group => new ApprovalStatisticsStruct()
                {
                    EntityId = group.Key,
                    ApprovalHistories = group
                        .Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                        .OrderByDescending(item => item.CreatedOn)
                })
                .AsEnumerable();

            var statistics = new ApprovalStatistics()
            {
                Approved = structuredHistories.Sum(entity => entity.ApprovedCount),
                Rejected = structuredHistories.Sum(entity => entity.RejectedCount)
            };
            return await Task.Run(() => new List<ApprovalStatistics>() { statistics }.AsQueryable());
        }

        private struct ApprovalStatisticsStruct
        {
            public Guid EntityId { get; set; }
            public IEnumerable<ApprovalHistory> ApprovalHistories { get; set; }

            public int ApprovedCount => ApprovalHistories.Count(entity => entity.ActionStatus == ApprovalAction.Approve);
            public int RejectedCount => ApprovalHistories.Count(entity => entity.ActionStatus == ApprovalAction.Reject);
        }
    }
}
