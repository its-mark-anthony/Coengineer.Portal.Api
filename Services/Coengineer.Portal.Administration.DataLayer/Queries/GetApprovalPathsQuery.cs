using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest _dbRequest;
        private readonly ApprovalPathsCriteria _criteria;

        public GetApprovalPathsQuery(
            AdministrationDbContext context,
            ApprovalPathsCriteria criteria,
            DbRequest dbRequest = null)
        {
            _context = context;
            _dbRequest = dbRequest;
            _criteria = criteria;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            var query = _context.ApprovalPaths
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    approvalPath => approvalPath.Id.Equals(_criteria.Id))

                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems,
                    approvalPath => approvalPath.ApprovalPathItems);

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
