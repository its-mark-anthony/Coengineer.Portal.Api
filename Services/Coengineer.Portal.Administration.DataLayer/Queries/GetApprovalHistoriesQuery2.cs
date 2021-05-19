using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalHistoriesQuery2 : DbQueryBase<ApprovalHistory, ApprovalHistoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalHistoriesQuery2(
            AdministrationDbContext context,
            Request<ApprovalHistoriesCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.ModuleCode.HasValue,
                    history => history.ModuleCode.Equals(Criteria.ModuleCode.Value))
                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    history => history.EntityId.Equals(Criteria.EntityId.Value));

            query = query.
                IncludeOrderByCollection(
                    new OrderByCollection<ApprovalHistory>(
                        SortOrder.Descending,
                        property => property.ApprovedOn));
            return await Task.Run(() => query);
        }
    }
}
