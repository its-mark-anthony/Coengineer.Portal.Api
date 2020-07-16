using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    [BypassSecurityChain]
    public class GetReportsQuery : DbQueryCollectionBase<Report>
    {
        private readonly DbRequest _request;
        private readonly AdministrationDbContext _context;

        public GetReportsQuery(
            AdministrationDbContext context,
            DbRequest request)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<Report>> PerformQueryAsync()
        {
            var query = await FilterEntitiesAsync(_context, _request);

            return query
                .Include(report => report.User)
                .Include(report => report.ReportTemplate)
                .Include(report => report.Module)
                .Include(report => report.ReportColumns)
                    .ThenInclude(reportColumn => reportColumn.Column)
                        .ThenInclude(column => column.Module);
        }
    }
}
