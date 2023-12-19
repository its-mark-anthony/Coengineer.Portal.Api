using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathItemListQuery :
        IDbQuery2<ApprovalPathItemDto, ApprovalPathItemListCriteria>
    { }

    public class ApprovalPathItemListQuery :
        DbQueryBase2<ApprovalPathItemDto, ApprovalPathItemListCriteria>,
        IApprovalPathItemListQuery
    {

        public ApprovalPathItemListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ApprovalPathItemDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ApprovalPathItems
                .AsNoTracking()
                .Include(entity => entity.Approver)
                    .ThenInclude(entity => entity.User)
                .Include(entity => entity.ApprovalPathItemStatuses)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ApproverId.HasValue,
                    entity => entity.ApproverId.Equals(_criteria.ApproverId))
                .ConditionalWhere(() => _criteria.ApprovalPathId.HasValue,
                    entity => entity.ApprovalPathId.Equals(_criteria.ApprovalPathId))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.Approver.UserId == _criteria.UserId)
                .Where(entity => entity.IsActive);

            return query
                .OrderBy(entity => entity.ApprovalOrderNumber)
                .Select(entity => ApprovalPathMapping.MapToApprovalPathItemDto(entity));
        }
    }

    public class ApprovalPathItemListCriteria : BaseFilterCriteria
    {
        public Guid? ApprovalPathId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid? UserId { get; set; }
    }
}
