using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalStatusesQuery : DbQueryBase<ApprovalStatusItem>
    {
        private readonly AdministrationDbContext _context;
        private readonly ApprovalStatusesRequestDto _request;
        private readonly Guid _loggedInUserId;

        public GetApprovalStatusesQuery(
            AdministrationDbContext context,
            ApprovalStatusesRequestDto request,
            Guid loggedInUserId)
        {
            _context = context;
            _request = request;
            _loggedInUserId = loggedInUserId;
        }

        protected async override Task<IQueryable<ApprovalStatusItem>> PerformQueryAsync()
        {
            // Gets all approval histories of request entity
            var approvalHistoryGroups = _context.ApprovalHistories
                .WherePropertyExists(_request.Data,
                    (source => source.EntityId, target => target.EntityId),
                    (source => source.ModuleCode, target => target.EntityType))
                .AsEnumerable()
                .GroupBy(history => history.EntityId);

            if (approvalHistoryGroups.IsNullOrEmpty())
            {
                return new List<ApprovalStatusItem>().AsQueryable();
            }

            // Gets recent approval history batchsequence number from entity
            var recentHistoriesStruct = approvalHistoryGroups
                .Where(group => group.Count() > 0)
                .Select(group => new ApprovalHistoryStruct()
                {
                    EntityId = group.Key,
                    ApprovalHistories = group
                        .Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                        .OrderByDescending(item => item.CreatedOn)
                })
                .AsEnumerable();

            // Gets the approval path of the user based on module code
            // We need to separate the call for obtaining the approval path since the UserId on ApprovalHistoryStruct
            // was not yet rendered or resolved.
            var approvalPathStruct = recentHistoriesStruct
                .Select(history => new ApprovalPathStruct()
                {
                    EntityId = history.EntityId,
                    ApprovalPath = _context.UserModuleApprovalPaths
                        .Include(entity => entity.Module)
                        .Include(entity => entity.ApprovalPath)
                            .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                                .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                                    .ThenInclude(approver => approver.User)
                        .Where(entity => entity.UserId == history.UserId 
                            && entity.Module.Code == history.EntityType)
                        .FirstOrDefault()?.ApprovalPath
                })
                .AsEnumerable();

            // Return the approval status based on each group items
            var approvalStatuses = new List<ApprovalStatusItem>();
            var recentHistoriesRecordList = recentHistoriesStruct.ToList();
            var approvalPathRecordList = approvalPathStruct.ToList();

            for (int entityIdx = 0; entityIdx < approvalPathRecordList.Count(); entityIdx++)
            {
                var recentHistory = recentHistoriesRecordList[entityIdx].ApprovalHistories.FirstOrDefault();

                var previousApprover = new GetApprovalQueueApproverQuery(
                    _context, MovementType.Backward, recentHistory)
                    .ExecuteQueryAsync()
                    .Result.Data.FirstOrDefault();

                var nextApprover = new GetApprovalQueueApproverQuery(
                    _context, MovementType.Forward, recentHistory)
                    .ExecuteQueryAsync()
                    .Result.Data.FirstOrDefault();

                var approvalStatusItem = new ApprovalStatusItem()
                {
                    EntityId = recentHistoriesRecordList[entityIdx].EntityId,
                    EntityType = recentHistoriesRecordList[entityIdx].EntityType,
                    Status = recentHistoriesRecordList[entityIdx].ApprovalStatus,
                    ApprovalProcessor = new ApprovalProcessor()
                    {
                        NextApprover = nextApprover == null ? null : nextApprover?.GenerateDisplayName(),
                        NextApproverId = nextApprover?.Id,
                        PreviousApprover = previousApprover == null ? null : previousApprover?.GenerateDisplayName(),
                        PreviousApproverId = previousApprover?.Id,
                        isPendingOnOthers = _loggedInUserId != nextApprover?.UserId
                    }
                };
                approvalStatuses.Add(approvalStatusItem);
            }

            return await Task.Run(() => approvalStatuses.AsQueryable());
        }

        private struct ApprovalHistoryStruct
        {
            public Guid EntityId { get; set; }
            public IEnumerable<ApprovalHistory> ApprovalHistories { get; set; }

            public Guid UserId => ApprovalHistories?.FirstOrDefault()?.UserId ?? Guid.Empty;
            public ModuleCode EntityType => ApprovalHistories?.FirstOrDefault()?.ModuleCode ?? ModuleCode.None;
            public ApprovalStatus ApprovalStatus => ApprovalHistories?.FirstOrDefault()?.EntityStatus ?? ApprovalStatus.None;
        }

        private struct ApprovalPathStruct
        {
            public Guid EntityId { get; set; }
            public ApprovalPath ApprovalPath { get; set; }

            public IEnumerable<ApprovalPathItem> ApprovalPathItems => ApprovalPath?.ApprovalPathItems
                .Where(entity => entity.Status == ActivationStatus.Active)
                .OrderBy(entity => entity.ApprovalOrderNumber)
                .AsEnumerable();
        }
    }
}
