using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetApproversQuery(AdministrationDbContext context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            var filterQueryResult = await FilterEntitiesAsync(_context, _request);
            return filterQueryResult
                .Include(approver => approver.User)
                .Include(approver => approver.ApprovalPath);
        }
    }
}
