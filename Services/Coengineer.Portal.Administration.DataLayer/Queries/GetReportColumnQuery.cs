using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer.Queries
{
    public class GetReportColumnQuery : DbQueryBase<ReportColumn>
    {
        private readonly Guid _id;
        private readonly AdministrationDbContext _context;

        public GetReportColumnQuery(
            AdministrationDbContext context,
            Guid id)
        {
            _context = context;
            _id = id;
        }

        protected async override Task<ReportColumn> PerformQueryAsync()
            => await _context.ReportColumns
                .AsNoTracking()
                .FirstOrDefaultAsync(reportColumn => reportColumn.Id.Equals(_id));
    }
}
