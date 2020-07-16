using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    [BypassSecurityChain]
    public class GetReportQuery : DbQueryBase<Report>
    {
        private readonly Guid _id;
        private readonly AdministrationDbContext _context;

        public GetReportQuery(
            AdministrationDbContext context,
            Guid id)
        {
            _id = id;
            _context = context;
        }

        protected async override Task<Report> PerformQueryAsync()
        {
            var query = await _context.Reports
                .Include(report => report.User)
                .Include(report => report.ReportTemplate)
                .Include(report => report.Module)
                .Include(report => report.ReportColumns)
                    .ThenInclude(reportColumn => reportColumn.Column)
                        .ThenInclude(column => column.Module)
                .AsNoTracking()
                .FirstOrDefaultAsync(report => report.Id == _id);

            return query;
        }
    }
}
