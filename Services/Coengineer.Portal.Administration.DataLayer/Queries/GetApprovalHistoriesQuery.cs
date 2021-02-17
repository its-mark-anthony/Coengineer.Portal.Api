using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalHistoriesQuery : DbQueryCollectionBase<ApprovalHistory>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ApprovalHistoriesCriteria> _dbRequest;
        private readonly ApprovalHistoriesCriteria _criteria;

        public GetApprovalHistoriesQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalHistoriesCriteria> dbRequest = null)
        {
            _context = context;
            _dbRequest = dbRequest;
            _criteria = _dbRequest?.Criteria ?? new ApprovalHistoriesCriteria();
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => _criteria.ModuleCode.HasValue,
                    history => history.ModuleCode.Equals(_criteria.ModuleCode.Value))
                .ConditionalWhere(() => _criteria.Status.HasValue,
                    history => history.Status.Equals(_criteria.Status.Value))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    history => history.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.ApproverId.HasValue,
                    history => history.ApproverId.Equals(_criteria.ApproverId.Value))
                .ConditionalWhere(() => !_criteria.EntityIds.IsNullOrEmpty(),
                    history => _criteria.EntityIds.Contains(history.EntityId))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    history => _criteria.Statuses.Contains(history.Status));

            query = query.
                IncludeOrderByCollection(
                    new OrderByCollection<ApprovalHistory>(
                        SortOrder.Ascending,
                        property => property.ApprovedOn));

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
