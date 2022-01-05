using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportColumnsQuery : DbQueryBase<ReportColumn>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _reportId;

        public GetReportColumnsQuery(
            AdministrationDbContext context,
            Guid reportId)
            : base(context.UserContextService)
        {
            _context = context;
            _reportId = reportId;
        }

        protected async override Task<IQueryable<ReportColumn>> PerformQueryAsync()
        {
            var query = _context.ReportColumns
                .Where(entity => entity.ReportId == _reportId);

            return await Task.Run(() => query);
        }
    }
}
