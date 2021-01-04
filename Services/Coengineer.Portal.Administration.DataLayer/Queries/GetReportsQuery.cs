using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportsQuery : DbQueryCollectionBase<Report>
    {
        private readonly DbRequest<ReportsCriteria> _request;
        private readonly AdministrationDbContext _context;

        public GetReportsQuery(
            AdministrationDbContext context,
            DbRequest<ReportsCriteria> request)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<Report>> PerformQueryAsync()
        {
            var query = await FilterEntitiesAsync(_context, _request);
            TotalCount = query.Count();

            query = query.Include(report => report.User)
                .Include(report => report.ModuleTemplate)
                .Include(report => report.Module)
                .Include(report => report.ReportColumnGroups)
                    .ThenInclude(reportColumnGroup => reportColumnGroup.ReportColumns)
                        .ThenInclude(reportColumn => reportColumn.Column)
                .Include(report => report.ReportFilterColumnGroups)
                    .ThenInclude(reportFilterColumnGroup => reportFilterColumnGroup.ReportFilters)
                        .ThenInclude(reportFilter => reportFilter.Column)
                .Include(report => report.ReportRowGroups)
                    .ThenInclude(reportRowGroup => reportRowGroup.ReportColumn)
                        .ThenInclude(reportColumn => reportColumn.Column)
                .AsNoTracking();

            query = query.AsEnumerable()
                .Select(report =>
                {
                    report.ReportColumnGroups = report.ReportColumnGroups
                        .Select(reportColumnGroup =>
                        {
                            reportColumnGroup.ReportColumns = reportColumnGroup.ReportColumns
                                .AsQueryable()
                                .ToOrderedHashset(reportColumn => reportColumn.DisplayOrder);
                            return reportColumnGroup;
                        })
                        .AsQueryable()
                        .ToOrderedHashset(reportColumnGroup => reportColumnGroup.DisplayOrder);

                    report.ReportFilterColumnGroups = report.ReportFilterColumnGroups
                        .Select(reportFilterColumnGroup =>
                        {
                            reportFilterColumnGroup.ReportFilters = reportFilterColumnGroup.ReportFilters
                                .AsQueryable()
                                .ToOrderedHashset(reportFilter => reportFilter.DisplayOrder);
                            return reportFilterColumnGroup;
                        })
                        .AsQueryable()
                        .ToOrderedHashset(reportFilterColumnGroup => reportFilterColumnGroup.DisplayOrder);

                    report.ReportRowGroups = report.ReportRowGroups
                        .AsQueryable()
                        .ToOrderedHashset(reportRowGroup => reportRowGroup.DisplayOrder);

                    return report;
                })
                .AsQueryable();

            return query;
        }
    }
}
