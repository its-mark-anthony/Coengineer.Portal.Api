using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportRowGroupsQuery : DbQueryBase<ReportRowGroup>
    {
        private readonly AdministrationDbContext _context;
        private readonly Guid _reportId;

        public GetReportRowGroupsQuery(
            AdministrationDbContext context,
            Guid reportId)
            : base(context.UserContextService)
        {
            _context = context;
            _reportId = reportId;
        }

        protected async override Task<IQueryable<ReportRowGroup>> PerformQueryAsync()
        {
            var query = _context.ReportRowGroups
                .Include(entity => entity.ReportColumn)
                .Where(entity => entity.ReportId == _reportId);

            return await Task.Run(() => query);
        }
    }
}
