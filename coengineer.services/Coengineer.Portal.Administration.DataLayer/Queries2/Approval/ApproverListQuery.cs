using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApproverListQuery :
        IDbQuery2<ApproverDto, ApprovalListCriteria>
    { }

    public class ApproverListQuery :
        DbQueryBase2<ApproverDto, ApprovalListCriteria>,
        IApproverListQuery
    {

        public ApproverListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ApproverDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Approvers
                .AsNoTracking()
                .Include(approver => approver.User)
                .ConditionalWhere(() => _criteria.ActiveUsersOnly,
                    entity => entity.User.IsActive)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    approver => approver.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    approver => approver.UserId.Equals(_criteria.UserId))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.UserFullName),
                    (_criteria.UserFullName,
                        entity => $"{entity.User.FirstName} {entity.User.MiddleName} {entity.User.LastName}"));

            return query
                .Select(entity => ApproverMapping.MapToApproverDto(entity));
        }
    }

    public class ApprovalListCriteria : BaseFilterCriteria
    {
        public string UserFullName { get; set; }

        public Guid? UserId { get; set; }

        public bool ActiveUsersOnly { get; set; } = true;
    }
}
