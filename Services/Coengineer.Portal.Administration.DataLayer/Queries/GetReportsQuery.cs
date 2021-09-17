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
                .Include(report => report.ReportColumns)
                .Include(report => report.ReportFilterGroups)
                    .ThenInclude(group => group.ReportFilters)
                .Include(report => report.ReportRowGroups)
                    .ThenInclude(group => group.ReportColumn)

                .WherePropertyExists(Criteria.EntityTypes,
                    (source => source.EntityType, targetType => targetType))
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    report => report.Id.Equals(Criteria.Id.Value))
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
                    new OrderByCollection<Report, ReportFilterGroup>(
                        SortOrder.Ascending,
                        entity => entity.ReportFilterGroups,
                        property => property.DisplayOrder))
                .IncludeOrderByCollection(
                    new OrderByCollection<Report, ReportFilterGroup, ReportFilter>(
                        SortOrder.Ascending,
                        entity => entity.ReportFilterGroups,
                        columnGroup => columnGroup.ReportFilters,
                        property => property.DisplayOrder));

            return await Task.Run(() => query);
        }
    }
}
