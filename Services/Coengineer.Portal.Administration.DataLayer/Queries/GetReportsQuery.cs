using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
            var query = _context.Reports
                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    report => report.Id.Equals(_request.Criteria.Id.Value))

                .ConditionalInclude(() => _request.Criteria.IncludeUser,
                    report => report.User)
                .ConditionalInclude(() => _request.Criteria.IncludeModuleTemplate,
                    report => report.ModuleTemplate)
                .ConditionalInclude(() => _request.Criteria.IncludeModule,
                    report => report.Module)
                .ConditionalInclude(() => _request.Criteria.IncludeColumns,
                    report => report.ReportColumns,
                    reportColumn => reportColumn.Column)
                .ConditionalInclude(() => _request.Criteria.IncludeFilterColumns,
                    report => report.ReportFilterColumnGroups,
                    group => group.ReportFilters,
                    filter => filter.Column)
                .ConditionalInclude(() => _request.Criteria.IncludeRowGroups,
                    report => report.ReportRowGroups,
                    group => group.ReportColumn,
                    column => column.Column)
                .AsNoTracking();

            if (_request.Criteria.SortColumns)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Report, ReportColumn>(
                            SortOrder.Ascending,
                            entity => entity.ReportColumns,
                            property => property.DisplayOrder))
                    .AsNoTracking();
            }

            if (_request.Criteria.SortFilterColumns)
            {
                query = query
                    .AsEnumerable()
                    .Select(report =>
                    {
                        if (_request.Criteria.SortFilterColumns)
                        {
                            report.ReportFilterColumnGroups = report.ReportFilterColumnGroups
                                .AsQueryable()
                                .IncludeOrderByCollection(
                                    new OrderByCollection<ReportFilterColumnGroup, ReportFilter>(
                                        SortOrder.Ascending,
                                        entity => entity.ReportFilters,
                                        property => property.DisplayOrder));
                        }

                        return report;
                    })
                    .AsQueryable()
                    .AsNoTracking();
            }

            if (_request.Criteria.SortColumnFilterGroups)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Report, ReportFilterColumnGroup>(
                            SortOrder.Ascending,
                            entity => entity.ReportFilterColumnGroups,
                            property => property.DisplayOrder))
                    .AsNoTracking();
            }

            if (_request.Criteria.SortRowGroups)
            {
                query = query
                    .IncludeOrderByCollection(
                         new OrderByCollection<Report, ReportRowGroup>(
                             SortOrder.Ascending,
                             entity => entity.ReportRowGroups,
                             property => property.DisplayOrder))
                    .AsNoTracking();
            }

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
