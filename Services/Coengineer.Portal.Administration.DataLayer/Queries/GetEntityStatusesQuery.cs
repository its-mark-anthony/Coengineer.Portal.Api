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
    public class GetEntityStatusesQuery : DbQueryBase<EntityStatus, EntityStatusCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetEntityStatusesQuery(
            AdministrationDbContext context,
            Request<EntityStatusCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<EntityStatus>> PerformQueryAsync()
        {
            var moduleInfo = await _context.Modules
                .FirstOrDefaultAsync(module => module.Code == Criteria.ModuleCode);
            if (moduleInfo == null)
                return null;

            var historyRequest = new Request<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
            {
                ModuleCode = Criteria.ModuleCode,
                UserIds = Criteria.UserIds,
                EntityIds = Criteria.EntityIds,
                ApproverIds = Criteria.ApproverIds,
                LatestBatchOnly = true
            });
            var historyQuery = new GetApprovalHistoriesQuery(_context, historyRequest);
            var historyResponse = await historyQuery.ExecuteQueryAsync();
            if (historyResponse.Failed)
                throw new Exception(historyResponse.ErrorMessage);
            if (historyResponse.Data.IsNullOrEmpty())
                return new List<EntityStatus>().AsQueryable();

            var histories = historyResponse.Data;
            var userPathRequest = new Request<UserModuleApprovalPathsCriteria>(new UserModuleApprovalPathsCriteria()
            {
                ModuleId = moduleInfo.Id,
                UserIds = histories.Select(history => history.UserId).Distinct(),
                IncludeApprovalPath = true,
                IncludeApprovalPathItems = true
            });
            var userPathQuery = new GetUserModuleApprovalPathsQuery(_context, userPathRequest);
            var userPathResponse = await userPathQuery.ExecuteQueryAsync();
            if (userPathResponse.Failed)
                throw new Exception(userPathResponse.ErrorMessage);
            if (userPathResponse.Data.IsNullOrEmpty())
                return new List<EntityStatus>().AsQueryable();

            var userPaths = userPathResponse.Data;
            var approverRequest = new Request<ApproversCriteria>(new ApproversCriteria()
            {
                Ids = histories
                    .Where(history => history.ApproverId.HasValue) 
                    .Select(history => history.ApproverId.Value)
                    .Distinct(),
                ActiveUsersOnly = false
            });
            var approverQuery = new GetApproversQuery(_context, approverRequest);
            var approverResponse = await approverQuery.ExecuteQueryAsync();
            if (approverResponse.Failed)
                throw new Exception(approverResponse.ErrorMessage);
            if (approverResponse.Data.IsNullOrEmpty())
                return null;

            var approvers = approverResponse.Data;
            var entityStatuses = histories
                .AsEnumerable()
                .GroupBy(history => history.EntityId)
                .Select(entityHistories =>
                {
                    var approvalSequenceNumber = entityHistories
                        .Where(history => history.ActionStatus == ApprovalAction.Approve)
                        .Count() + 1;
                    var lastHistory = entityHistories.OrderBy(history => history.ApprovedOn).LastOrDefault();
                    var lastApprover = lastHistory.ApproverId.HasValue ?
                        approvers.FirstOrDefault(approver => approver.Id == lastHistory.ApproverId.Value) : null;
                    var userPath = userPaths.FirstOrDefault(userPath => userPath.UserId == lastHistory.UserId);
                    var pendingApprover = lastHistory.EntityStatus == ApprovalStatus.Approved ? null
                        : userPath?.ApprovalPath.ApprovalPathItems
                            .FirstOrDefault(item => item.ApprovalOrderNumber == approvalSequenceNumber)?.Approver;

                    return new EntityStatus()
                    {
                        EntityId = lastHistory.EntityId,
                        Status = lastHistory.EntityStatus,
                        LastApproverUserId = lastApprover?.UserId,
                        LastApproverName = lastApprover == null
                            ? null : $"{lastApprover.User.FirstName} {lastApprover.User.LastName}".Trim(),
                        PendingApproverUserId = pendingApprover?.UserId,
                        PendingApproverName = pendingApprover == null
                            ? null :  $"{pendingApprover?.User.FirstName} {pendingApprover?.User.LastName}".Trim(),
                        IsForFinalApprove = approvalSequenceNumber == userPath?.ApprovalPath.ApprovalPathItems.Count()
                    };
                })
                .AsQueryable();

            return entityStatuses;
        }
    }
}
