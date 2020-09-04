using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportTemplatesQuery : DbQueryCollectionBase<ReportTemplate>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest _request;

        public GetReportTemplatesQuery(
            AdministrationDbContext context,
            DbRequest request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<ReportTemplate>> PerformQueryAsync()
        {
            var query = await FilterEntitiesAsync(_context, _request);

            query = query
                .Include(report => report.Module)
                .Include(report => report.ReportTemplateColumns)
                    .ThenInclude(reportTemplateColumn => reportTemplateColumn.Column);

            query = query
                .AsEnumerable()
                .Select(reportTemplate =>
                {
                    reportTemplate.ReportTemplateColumns = reportTemplate.ReportTemplateColumns
                        .AsQueryable()
                        .ToOrderedHashset(reportTemplateColumn => reportTemplateColumn.DisplayOrder);
                    return reportTemplate;
                })
                .AsQueryable();

            return query;
        }
    }
}
