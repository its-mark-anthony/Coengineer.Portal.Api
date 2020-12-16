using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportQuery : DbQueryBase<Report>
    {
        private readonly ReportCriteria _criteria;
        private readonly AdministrationDbContext _context;

        public GetReportQuery(
            AdministrationDbContext context,
            ReportCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected async override Task<Report> PerformQueryAsync()
        {
            var query = await _context.Reports
                .Include(report => report.User)
                .Include(report => report.ModuleTemplate)
                .Include(report => report.Module)
                .Include(report => report.ReportColumnGroups)
                    .ThenInclude(reportColumnGroups => reportColumnGroups.ReportColumns)
                        .ThenInclude(reportColumn => reportColumn.Column)
                .Include(report => report.ReportFilterColumnGroups)
                    .ThenInclude(reportFilterColumnGroup => reportFilterColumnGroup.ReportFilters)
                        .ThenInclude(reportFilter => reportFilter.Column)
                .Include(report => report.ReportRowGroups)
                    .ThenInclude(reportRowGroup => reportRowGroup.ReportColumn)
                        .ThenInclude(reportColumn => reportColumn.Column)
                .AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    report => report.Id == _criteria.Id)
                .FirstOrDefaultAsync();

            if (query == null) return query;

            query.ReportColumnGroups = query.ReportColumnGroups
                .Select(reportColumnGroup =>
                {
                    reportColumnGroup.ReportColumns = reportColumnGroup.ReportColumns
                        .AsQueryable()
                        .ToOrderedHashset(reportColumn => reportColumn.DisplayOrder);
                    return reportColumnGroup;
                })
                .AsQueryable()
                .ToOrderedHashset(reportColumnGroup => reportColumnGroup.DisplayOrder);

            query.ReportFilterColumnGroups = query.ReportFilterColumnGroups
                .Select(reportFilterColumnGroup =>
                {
                    reportFilterColumnGroup.ReportFilters = reportFilterColumnGroup.ReportFilters
                        .AsQueryable()
                        .ToOrderedHashset(reportFilter => reportFilter.DisplayOrder);
                    return reportFilterColumnGroup;
                })
                .AsQueryable()
                .ToOrderedHashset(reportFilterColumnGroup => reportFilterColumnGroup.DisplayOrder);

            query.ReportRowGroups = query.ReportRowGroups
                .AsQueryable()
                .ToOrderedHashset(reportRowGroup => reportRowGroup.DisplayOrder);

            return query;
        }
    }
}
