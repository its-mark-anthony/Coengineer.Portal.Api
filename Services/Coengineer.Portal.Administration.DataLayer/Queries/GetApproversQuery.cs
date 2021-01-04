using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ApproversCriteria> _dbRequest;
        private readonly ApproversCriteria _criteria;

        public GetApproversQuery(
            AdministrationDbContext context,
            DbRequest<ApproversCriteria> dbRequest = null)
        {
            _context = context;
            _dbRequest = dbRequest;
            _criteria = _dbRequest?.Criteria ?? new ApproversCriteria();
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            var query = _context.Approvers
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    approver => approver.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    approver => approver.UserId.Equals(_criteria.UserId))

                .ConditionalInclude(() => _criteria.IncludeUser,
                    approver => approver.User);

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
