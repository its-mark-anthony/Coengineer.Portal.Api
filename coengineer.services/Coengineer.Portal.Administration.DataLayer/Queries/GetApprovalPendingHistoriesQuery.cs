using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPendingHistoriesQuery : DbQueryBase<ApprovalHistory, ApprovalQueueCriteria>
    {
        private readonly AdministrationDbContext _context;


        public GetApprovalPendingHistoriesQuery(
            AdministrationDbContext context,
            Request<ApprovalQueueCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            // Gets all list of currently logged-in user approval paths
            // Include others approvals gets all lists of approval paths for all users
            var userApprovalPaths = _context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .ConditionalWhere(() => !Criteria.IncludeOthersApproval,
                    entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == Criteria.ApproverUserId))
                .AsEnumerable();

            // Gets all the users assigned to my/all approval path
            var usersAssigned = _context.UserModuleApprovalPaths
                .Include(entity => entity.User)
                .Where(entity => entity.ModuleCode == Criteria.EntityType && 
                    userApprovalPaths.Any(approvalPath => approvalPath.Id == entity.ApprovalPathId) &&
                    entity.User.IsActive)
                .Select(entity => entity.User)
                .AsEnumerable();

            // Get all the entities assigned to my/all approval path
            var entitiesAssigned = _context.EntityModuleApprovalPaths
                .Where(entity => entity.ModuleCode == Criteria.EntityType &&
                    userApprovalPaths.Any(approvalPath => approvalPath.Id == entity.ApprovalPathId))
                .ConditionalWhere(() => Criteria.EntityReferenceId.HasValue,
                       entity => entity.EntityId == Criteria.EntityReferenceId.Value)
                .Select(entity => entity)
                .AsEnumerable();

            // Gets the associated approver for the logged in user
            var userApprover = userApprovalPaths
                .SelectMany(entity => entity.ApprovalPathItems.Select(approvalItem => approvalItem.Approver))
                .Where(approver => approver.UserId == Criteria.ApproverUserId)
                .FirstOrDefault();

            // Gets all Waiting for approvals list id and set the pagination for it
            // because we cannot call the groupBy clause here since it will be loaded all records in memory that takes forever.
            // However, the issue on this one is its fully dependent on CreatedOn, so once the
            // CreatedOn is incorrectly added in the database, the record will mess up
            var orderedHistories = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.IsUnderEntityApprovalPath,
                    entity => entity.ModuleCode == Criteria.EntityType &&
                    entitiesAssigned.Any(approvalPaths => approvalPaths.EntityId == entity.EntityReferenceId))
                .ConditionalWhere(() => !Criteria.IsUnderEntityApprovalPath,
                    entity => entity.ModuleCode == Criteria.EntityType &&
                    usersAssigned.Any(user => user.Id == entity.UserId))
                .Include(entity => entity.User)
                .Include(entity => entity.Approver)
                    .ThenInclude(approver => approver.User)
                .OrderByDescending(entity => entity.CreatedOn);

            // Need to filter user details if keyword is provided since approval history doesn't have user details
            // User id will then be used to filter approval history
            var userIds = new List<Guid>();
            if (!string.IsNullOrWhiteSpace(Criteria.UserName))
                userIds = await GetUserIdAsync();

            // Need to filter based on createdon where status is draft
            var entityIds = new List<Guid>();
            if (Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue)
            {
                if (Criteria.EntityType.Equals(EntityType.Timesheet))
                {
                    entityIds = await orderedHistories
                        .Where(source => _context.Timesheets.Any(timesheet => timesheet.Id.Equals(source.EntityId) &&
                                timesheet.DateFrom >= Criteria.DateFrom.Value &&
                                timesheet.DateTo <= Criteria.DateTo.Value))
                        .Select(history => history.EntityId)
                        .Distinct()
                        .ToListAsync();
                }
                else if (Criteria.EntityType.Equals(EntityType.Timeoff))
                {
                    entityIds = await orderedHistories
                        .Where(source => _context.TimeoffRanges.Any(range => range.Id.Equals(source.EntityId) &&
                            range.StartDate >= Criteria.DateFrom.Value &&
                            range.EndDate <= Criteria.DateTo.Value))
                        .Select(history => history.EntityId)
                        .Distinct()
                        .ToListAsync();
                }
            }

            // Finds all pending histories with the latest batch number and creation
            var pendingHistories = orderedHistories
                .Where(source => !orderedHistories.Any(target =>
                    source.EntityId == target.EntityId &&
                    source.BatchNumber <= target.BatchNumber &&
                    source.CreatedOn < target.CreatedOn))

                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    source => Criteria.Statuses.Contains(source.EntityStatus))
                .ConditionalWhere(() => Criteria.Statuses.IsNullOrEmpty(),
                    source => source.EntityStatus == ApprovalStatus.WaitingForApproval)
                .ConditionalWhere(() => !Criteria.Others,
                    source => !source.NextApproverId.HasValue || source.NextApproverId == userApprover.Id)
                .WherePropertyExists(userIds,
                    (source => source.UserId, targetId => targetId))
                .WherePropertyExists(entityIds,
                    (source => source.EntityId, targetId => targetId));

            // Obtain only valid approval histories
            pendingHistories = pendingHistories
                .ConditionalWhere(() => Criteria.EntityType.Equals(EntityType.Timesheet),
                    source => _context.Timesheets.Any(timesheet => timesheet.Id.Equals(source.EntityId)))
                .ConditionalWhere(() => Criteria.EntityType.Equals(EntityType.Timeoff),
                    source => _context.TimeoffRanges.Any(timeoff => timeoff.Id.Equals(source.EntityId)));

            // TODO(apascual): Compare this query result against the pendingApprovalsQuery on unit test
            //var testGroup = _context.ApprovalHistories
            //    .Where(entity => entity.ModuleCode == Criteria.EntityType &&
            //        usersAssigned.Any(user => user.Id == entity.UserId))
            //    .Include(entity => entity.User)
            //    .OrderByDescending(entity => entity.BatchNumber)
            //    .OrderByDescending(entity => entity.CreatedOn)
            //    .AsEnumerable()
            //    .GroupBy(entity => entity.EntityId)
            //    .Select(group => group.OrderByDescending(item => item.BatchNumber).FirstOrDefault())
            //    .Where(source => source.EntityStatus == ApprovalStatus.WaitingForApproval)
            //    .ToList();

            return await Task.Run(() => pendingHistories);
        }

        private async Task<List<Guid>> GetUserIdAsync()
        {
            try
            {
                return await Task.Run(() =>
                    _context.Users
                        .ConditionalWhereContains(
                            (() => !string.IsNullOrWhiteSpace(Criteria.UserName),
                                Criteria.UserName, user => user.FirstName),
                            (() => !string.IsNullOrWhiteSpace(Criteria.UserName),
                                Criteria.UserName, user => user.LastName))
                        .Select(user => user.Id).ToList());
            }
            catch (Exception)
            {
                return new List<Guid>();
            }
        }
    }
}
