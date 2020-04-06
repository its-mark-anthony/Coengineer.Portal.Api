using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class GetApproversQuery : DbQueryCollectionBase<Approver>
    {
        private readonly DbRequest _request;
        private readonly ApproversDbContext _context;

        public GetApproversQuery(DbRequest request, ApproversDbContext context)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            return await Task.Run(() =>
                _context.Approvers.AsQueryable()
                    .SelectPage(_request.Paging)
                    .AsNoTracking()
            );
        }
    }
}
