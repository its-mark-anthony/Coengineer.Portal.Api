using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetReportsQuery : DbQueryBase<Report, ReportsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetReportsQuery(
            AdministrationDbContext context,
            Request<ReportsCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Report>> PerformQueryAsync()
        {
            var query = _context.Reports
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    report => report.Id.Equals(Criteria.Id.Value))

                .ConditionalInclude(() => Criteria.IncludeUser,
                    report => report.User)
                .ConditionalInclude(() => Criteria.IncludeModuleTemplate,
                    report => report.ModuleTemplate)
                .ConditionalInclude(() => Criteria.IncludeModule,
                    report => report.Module)
                .ConditionalInclude(() => Criteria.IncludeColumns,
                    report => report.ReportColumns,
                    reportColumn => reportColumn.Column)
                .ConditionalInclude(() => Criteria.IncludeFilterColumns,
                    report => report.ReportFilterColumnGroups,
                    group => group.ReportFilters,
                    filter => filter.Column)
                .ConditionalInclude(() => Criteria.IncludeRowGroups,
                    report => report.ReportRowGroups,
                    group => group.ReportColumn,
                    column => column.Column)
                .AsNoTracking();

            if (Criteria.SortColumns)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Report, ReportColumn>(
                            SortOrder.Ascending,
                            entity => entity.ReportColumns,
                            property => property.DisplayOrder))
                    .AsNoTracking();
            }

            if (Criteria.SortFilterColumns)
            {
                query = query
                    .AsEnumerable()
                    .Select(report =>
                    {
                        if (Criteria.SortFilterColumns)
                        {
                            report.ReportFilterColumnGroups = report.ReportFilterColumnGroups
                                .AsQueryable()
                                .IncludeOrderByCollection(
                                    new OrderByCollection<ReportFilterColumnGroup, ReportFilter>(
                                        SortOrder.Ascending,
                                        entity => entity.ReportFilters,
                                        property => property.DisplayOrder))
                                .ToHashSet();
                        }

                        return report;
                    })
                    .AsQueryable()
                    .AsNoTracking();
            }

            if (Criteria.SortColumnFilterGroups)
            {
                query = query
                    .IncludeOrderByCollection(
                        new OrderByCollection<Report, ReportFilterColumnGroup>(
                            SortOrder.Ascending,
                            entity => entity.ReportFilterColumnGroups,
                            property => property.DisplayOrder))
                    .AsNoTracking();
            }

            if (Criteria.SortRowGroups)
            {
                query = query
                    .IncludeOrderByCollection(
                         new OrderByCollection<Report, ReportRowGroup>(
                             SortOrder.Ascending,
                             entity => entity.ReportRowGroups,
                             property => property.DisplayOrder))
                    .AsNoTracking();
            }

            return await Task.Run(() => query);
        }
    }
}
