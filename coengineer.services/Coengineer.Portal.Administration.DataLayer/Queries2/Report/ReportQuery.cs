using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportQuery :
        IDbQuery2<ReportDetailsDto, ReportCriteria>
    { }

    public class ReportQuery :
        DbQueryBase2<ReportDetailsDto, ReportCriteria>,
        IReportQuery
    {

        public ReportQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ReportDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Reports
                .Include(report => report.ReportColumns)
                .Include(group => group.ReportFilters)
                .Include(report => report.ReportRowGroups)
                    .ThenInclude(group => group.ReportColumn)

                // Filter by Tenant and Company
                .Where(report => report.TenantId == UserContext.TenantId &&
                    report.CompanyId == UserContext.CompanyId)
                .WherePropertyExists(_criteria.EntityTypes,
                    (source => source.EntityType, targetType => targetType))
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    report => report.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, entity => entity.Name),
                    (_criteria.Description, entity => entity.Description));

            return query.Select(report => new ReportDetailsDto
            {
                Id = report.Id,
                Name = report.Name,
                Description = report.Description,
                EntityType = report.EntityType,
                CreatedOn = report.CreatedOn,
                CreatorId = report.CreatorId,
                CreatedBy = report.CreatedBy,
                ReportFilters = report.ReportFilters.Select(filter => new ReportFilterDto
                {
                    Id = filter.Id,
                    DisplayOrder = filter.DisplayOrder,
                    FieldName = filter.FieldName,
                    DisplayName = filter.DisplayName,
                    DataType = filter.DataType,
                }).OrderBy(filter => filter.DisplayOrder).ToList(),
                ReportColumns = report.ReportColumns.Select(column => new ReportColumnDto
                {
                    Id = column.Id,
                    DisplayOrder = column.DisplayOrder,
                    FieldName = column.FieldName,
                    DisplayName = column.DisplayName,
                    DataType = column.DataType,
                    DataOperator = column.DataOperator,
                }).OrderBy(column => column.DisplayOrder).ToList(),
                ReportRowGroups = report.ReportRowGroups.Select(rowGroup => new ReportRowGroupDto
                {
                    Id = rowGroup.Id,
                    DisplayOrder = rowGroup.DisplayOrder,
                    ReportColumn = new ReportColumnDto
                    { 
                        Id = rowGroup.ReportColumn.Id,
                        DisplayOrder = rowGroup.ReportColumn.DisplayOrder,
                        FieldName = rowGroup.ReportColumn.FieldName,
                        DisplayName = rowGroup.ReportColumn.DisplayName,
                        DataType = rowGroup.ReportColumn.DataType,
                        DataOperator = rowGroup.ReportColumn.DataOperator,
                    }
                }).OrderBy(rowGroup => rowGroup.DisplayOrder).ToList(),
            });
        }
    }

    public class ReportCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Owner { get; set; }

        public IEnumerable<EntityType> EntityTypes { get; set; }
    }
}
