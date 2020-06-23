using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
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
                .Include(report => report.OwnerUser)
                .Include(report => report.ReportTemplate)
                .Include(report => report.ReportColumns)
                    .ThenInclude(report => report.Column)
                .AsNoTracking()
                .FirstOrDefaultAsync(report => report.Id == _id);

            // TODO: Make extension class for Include (returns List)
            query.ReportColumns = query.ReportColumns.ToList();

            return query;
        }
    }
}
