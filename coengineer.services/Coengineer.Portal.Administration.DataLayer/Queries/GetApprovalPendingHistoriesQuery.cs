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

            List<Guid> entityIds = default;
            if (Criteria.TargetEntityType.Equals(EntityType.Timesheet))
            {
                entityIds = _context.Timesheets.AsNoTracking()
                    .Where(t => t.TenantId == UserContext.TenantId && t.CompanyId == UserContext.CompanyId)
                    .ConditionalWhere(() => Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue,
                           t => t.DateFrom >= Criteria.DateFrom.Value &&
                                t.DateTo <= Criteria.DateTo.Value)
                    .Select(t => t.Id).ToList();
            }
            else if (Criteria.TargetEntityType.Equals(EntityType.Timeoff))
            {
                entityIds = _context.TimeoffRanges.AsNoTracking()
                    .Where(t => t.TenantId == UserContext.TenantId && t.CompanyId == UserContext.CompanyId)
                    .ConditionalWhere(() => Criteria.DateFrom.HasValue && Criteria.DateTo.HasValue,
                           t => t.StartDate >= Criteria.DateFrom.Value &&
                                t.EndDate <= Criteria.DateTo.Value)
                    .Select(t => t.Id).ToList();
            }
            else if (Criteria.TargetEntityType.Equals(EntityType.Procurement))
            {
                entityIds = _context.Procurements.AsNoTracking()
                    .Include(p => p.Project)
                    .Where(p => p.Project.TenantId == UserContext.TenantId && p.Project.CompanyId == UserContext.CompanyId)
                    .Select(p => p.Id).ToList();
            }
            else if (Criteria.TargetEntityType.Equals(EntityType.Invoice))
            {
                entityIds = _context.Invoices.AsNoTracking()
                    .Where(i => i.Project.TenantId == UserContext.TenantId && i.Project.CompanyId == UserContext.CompanyId)
                    .Select(i => i.Id).ToList();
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
                .Where(source => entityIds.Contains(source.EntityId))
                .ConditionalWhere(() => !userIds.IsNullOrEmpty(), source => userIds.Contains(source.UserId));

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
