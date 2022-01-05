using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportFiltersQuery : DbQueryBase<ReportFilter>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _reportId;

        public GetReportFiltersQuery(
            AdministrationDbContext context,
            Guid reportId)
            : base(context.UserContextService)
        {
            _context = context;
            _reportId = reportId;
        }

        protected async override Task<IQueryable<ReportFilter>> PerformQueryAsync()
        {
            var query = _context.ReportFilters
                .Where(entity => entity.ReportId == _reportId);

            return await Task.Run(() => query);
        }
    }
}
