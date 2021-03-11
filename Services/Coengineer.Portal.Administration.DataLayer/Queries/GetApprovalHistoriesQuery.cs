using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalHistoriesQuery : DbQueryBase<ApprovalHistory, ApprovalHistoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalHistoriesQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalHistoriesCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.ModuleCode.HasValue,
                    history => history.ModuleCode.Equals(Criteria.ModuleCode.Value))
                .ConditionalWhere(() => Criteria.Status.HasValue,
                    history => history.Status.Equals(Criteria.Status.Value))
                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    history => history.EntityId.Equals(Criteria.EntityId.Value))
                .ConditionalWhere(() => Criteria.ApproverId.HasValue,
                    history => history.ApproverId.Equals(Criteria.ApproverId.Value))
                .ConditionalWhere(() => !Criteria.EntityIds.IsNullOrEmpty(),
                    history => Criteria.EntityIds.Contains(history.EntityId))
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    history => Criteria.Statuses.Contains(history.Status));

            query = query.
                IncludeOrderByCollection(
                    new OrderByCollection<ApprovalHistory>(
                        SortOrder.Ascending,
                        property => property.ApprovedOn));

            return await Task.Run(() => query);
        }
    }
}
