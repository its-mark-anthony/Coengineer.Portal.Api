using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportFilterGroupsQuery : DbQueryBase<ReportFilterGroup>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _reportId;

        public GetReportFilterGroupsQuery(
            AdministrationDbContext context,
            Guid reportId)
        {
            _context = context;
            _reportId = reportId;
        }

        protected async override Task<IQueryable<ReportFilterGroup>> PerformQueryAsync()
        {
            var query = _context.ReportFilterGroups
                .Include(entity => entity.ReportFilters)
                .Where(entity => entity.ReportId == _reportId);

            return await Task.Run(() => query);
        }
    }
}
