using System.Data.Entity;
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

                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems && !_criteria.IncludeUser,
                    approvalPath => approvalPath.ApprovalPathItems)
                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems && _criteria.IncludeUser,
                    approvalPath => approvalPath.ApprovalPathItems, item => item.Approver, item => item.User);

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
