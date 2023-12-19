using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalApproversStatusQuery :
        IDbQuery2<ApproverSubStatusesDto, ApprovalApproversStatusQueryFilter>
    { }

    public class ApprovalApproversStatusQuery :
        DbQueryBase2<ApproverSubStatusesDto, ApprovalApproversStatusQueryFilter>,
        IApprovalApproversStatusQuery
    {

        public ApprovalApproversStatusQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ApproverSubStatusesDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            if (_criteria.ApproverSubStatusId.HasValue)
            {
                return context.ApprovalPathItemStatuses.AsNoTracking()
                    .Where(item => item.Id == _criteria.ApproverSubStatusId.Value)
                    .OrderBy(pathItem => pathItem.CreatedOn)
                    .Select(item => new ApproverSubStatusesDto
                    {
                        Id = item.Id,
                        SubStatus = item.SubStatus,
                    });
            }
            else
            {
                var approvalHistory = context.ApprovalHistories.AsNoTracking()
                    .Where(history => _criteria.ApprovalHistoryId == history.Id)
                    .FirstOrDefault();

                var query = context.EntityModuleApprovalPaths.AsNoTracking()
                    .Include(modulePath => modulePath.ApprovalPath)
                        .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                            .ThenInclude(pathItem => pathItem.ApprovalPathItemStatuses)
                    .Where(modulePath => modulePath.EntityId == approvalHistory.EntityReferenceId &&
                        modulePath.TargetEntityType == _criteria.TargetEntityType)
                    .SelectMany(userPath => userPath.ApprovalPath.ApprovalPathItems)
                    .Where(pathItem => pathItem.ApproverId == approvalHistory.NextApproverId)
                    .SelectMany(pathItem => pathItem.ApprovalPathItemStatuses);

                return query
                    .OrderBy(pathItem => pathItem.CreatedOn)
                    .Select(pathItem => new ApproverSubStatusesDto
                    {
                        Id = pathItem.Id,
                        SubStatus = pathItem.SubStatus,
                    });
            }

        }
    }

    public class ApprovalApproversStatusQueryFilter 
    {
        public Guid? ApproverSubStatusId { get; set; }

        public Guid ApprovalHistoryId { get; set; }
        public EntityType TargetEntityType { get; set; }
    }
}
