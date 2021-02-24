using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ApproversCriteria> _request;

        public GetApproversQuery(
            AdministrationDbContext context,
            DbRequest<ApproversCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            var query = _context.Approvers
                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    approver => approver.Id.Equals(_request.Criteria.Id))
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    approver => approver.UserId.Equals(_request.Criteria.UserId))
                .ConditionalInclude(() => _request.Criteria.IncludeUser,
                    approver => approver.User)
                .AsNoTracking();

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
