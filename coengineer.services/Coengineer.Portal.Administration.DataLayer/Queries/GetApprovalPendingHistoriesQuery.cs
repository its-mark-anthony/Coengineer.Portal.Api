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
                    .Any(approvalItem => approvalItem.Approver.UserId == Criteria.ApproverUserId));

            var approvalPathIds = userApprovalPaths.Select(entity => entity.Id);

            // Gets all the users assigned to my/all approval path
            IQueryable<Guid> assignedIds = default;
            if (Criteria.EntityType == EntityType.Project)
            {
                assignedIds = _context.Projects
                    .Include(entity => entity.EntityModuleApprovalPaths)
                    .Where(entity => entity.EntityModuleApprovalPaths
                       .Any(entityPath => entityPath.TargetEntityType == Criteria.TargetEntityType &&
                           entityPath.EntityType == Criteria.EntityType && approvalPathIds.Contains(entityPath.ApprovalPathId)))
                    .Select(entity => entity.Id);
            }
            else
            {
                assignedIds = _context.Users
               .Include(entity => entity.EntityModuleApprovalPaths)
               .Where(entity => entity.EntityModuleApprovalPaths
                   .Any(entityPath => entityPath.TargetEntityType == Criteria.TargetEntityType &&
                       entityPath.EntityType == Criteria.EntityType && approvalPathIds.Contains(entityPath.ApprovalPathId)) &&
                   entity.IsActive)
               .Select(entity => entity.Id);
            }

            // Get all the entities assigned to my/all approval path
            var entitiesAssigned = _context.EntityModuleApprovalPaths
                .Where(entity => entity.TargetEntityType == Criteria.TargetEntityType &&
                    approvalPathIds.Contains(entity.ApprovalPathId))
                .ConditionalWhere(() => Criteria.EntityReferenceId.HasValue,
                       entity => entity.EntityId == Criteria.EntityReferenceId.Value)
                .Select(entity => entity)
                .Distinct()
                .AsEnumerable();

            // Gets the associated approver for the logged in user
            var userApproverId = userApprovalPaths
                 .SelectMany(entity => entity.ApprovalPathItems.Select(approvalItem => approvalItem.Approver))
                 .Where(approver => approver.UserId == Criteria.ApproverUserId)
                 .Select(entity => entity.Id)
                 .FirstOrDefault();

            // Gets all Waiting for approvals list id and set the pagination for it
            // because we cannot call the groupBy clause here since it will be loaded all records in memory that takes forever.
            // However, the issue on this one is its fully dependent on CreatedOn, so once the
            // CreatedOn is incorrectly added in the database, the record will mess up
            var orderedHistories = _context.ApprovalHistories
                .Where(entity => entity.TargetEntityType == Criteria.TargetEntityType &&
                    entitiesAssigned.Any(approvalPaths => approvalPaths.EntityId == entity.EntityReferenceId) &&
                    (entity.EntityReferenceId.HasValue ? assignedIds.Contains(entity.EntityReferenceId.Value) : true))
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
                if (Criteria.TargetEntityType.Equals(EntityType.Timesheet))
                {
                    orderedHistories = orderedHistories
                        .Where(source => _context.Timesheets.Any(timesheet => timesheet.Id.Equals(source.EntityId) &&
                               timesheet.DateFrom >= Criteria.DateFrom.Value &&
                               timesheet.DateTo <= Criteria.DateTo.Value))
                        .OrderByDescending(entity => entity.CreatedOn);
                }
                else if (Criteria.TargetEntityType.Equals(EntityType.Timeoff))
                {
                    orderedHistories = orderedHistories
                        .Where(source => _context.TimeoffRanges.Any(timeoff => timeoff.Id.Equals(source.EntityId) &&
                               (timeoff.StartDate >= Criteria.DateFrom.Value && 
                                timeoff.EndDate <= Criteria.DateTo.Value)))
                        .OrderByDescending(entity => entity.CreatedOn);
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
                    source => !source.NextApproverId.HasValue || source.NextApproverId == userApproverId)
                .WherePropertyExists(userIds,
                    (source => source.UserId, targetId => targetId))
                .WherePropertyExists(entityIds,
                    (source => source.EntityId, targetId => targetId));

            // Obtain only valid approval histories
            pendingHistories = pendingHistories
                .ConditionalWhere(() => Criteria.TargetEntityType.Equals(EntityType.Timesheet),
                    source => _context.Timesheets.Any(timesheet => timesheet.Id.Equals(source.EntityId)))
                .ConditionalWhere(() => Criteria.TargetEntityType.Equals(EntityType.Timeoff),
                    source => _context.TimeoffRanges.Any(timeoff => timeoff.Id.Equals(source.EntityId)))
                .ConditionalWhere(() => Criteria.TargetEntityType.Equals(EntityType.Procurement),
                    source => _context.Procurements.Any(procurement => procurement.Id.Equals(source.EntityId)))
                .ConditionalWhere(() => Criteria.TargetEntityType.Equals(EntityType.Invoice),
                    source => _context.Procurements.Any(invoice => invoice.Id.Equals(source.EntityId)));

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
