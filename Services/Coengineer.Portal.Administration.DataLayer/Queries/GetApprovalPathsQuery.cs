using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetApprovalPathsQuery(AdministrationDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            return await FilterEntitiesAsync(_context, _request);
        }
    }
}
