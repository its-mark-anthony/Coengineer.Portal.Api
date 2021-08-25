using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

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

                .Include(report => report.User)
                .Include(report => report.ModuleTemplate)
                .Include(report => report.Module)
                .Include(report => report.ReportColumns)
                    .ThenInclude(reportColumn => reportColumn.Column)
                .Include(report => report.ReportFilterColumnGroups)
                    .ThenInclude(group => group.ReportFilters)
                        .ThenInclude(filter => filter.Column)
                .Include(report => report.ReportRowGroups)
                    .ThenInclude(group => group.ReportColumn)
                        .ThenInclude(column => column.Column)

                .ConditionalWhere(() => !Criteria.ModuleTypes.IsNullOrEmpty(),
                    entity => Criteria.ModuleTypes.Contains(entity.Module.Code))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Name),
                    (Criteria.Name, entity => entity.Name))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.Description, entity => entity.Description))

                .IncludeOrderByCollection(
                    new OrderByCollection<Report, ReportColumn>(
                        SortOrder.Ascending,
                        entity => entity.ReportColumns,
                        property => property.DisplayOrder))
                .IncludeOrderByCollection(
                    new OrderByCollection<Report, ReportRowGroup>(
                        SortOrder.Ascending,
                        entity => entity.ReportRowGroups,
                        property => property.DisplayOrder))
                .IncludeOrderByCollection(
                    new OrderByCollection<Report, ReportFilterColumnGroup>(
                        SortOrder.Ascending,
                        entity => entity.ReportFilterColumnGroups,
                        property => property.DisplayOrder))
                .IncludeOrderByCollection(
                    new OrderByCollection<Report, ReportFilterColumnGroup, ReportFilter>(
                        SortOrder.Ascending,
                        entity => entity.ReportFilterColumnGroups,
                        columnGroup => columnGroup.ReportFilters,
                        property => property.DisplayOrder));

            return await Task.Run(() => query);
        }
    }
}
