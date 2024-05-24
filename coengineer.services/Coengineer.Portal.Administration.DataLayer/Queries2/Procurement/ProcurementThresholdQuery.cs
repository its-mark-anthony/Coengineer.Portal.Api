using System;
using System.Linq;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementThresholdQuery :
        IDbQuery2<EntityThresholdDto, ProcurementThresholdQueryFilter>
    { }

    public class ProcurementThresholdQuery(
        AdministrationDbContext dbContext) :
        DbQueryBase2<EntityThresholdDto, ProcurementThresholdQueryFilter>(dbContext),
        IProcurementThresholdQuery
    {
        protected override IQueryable<EntityThresholdDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            return context.Procurements.AsNoTracking()
                .Include(procurement => procurement.Project)
                .Include(procurement => procurement.LineItems)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.ProcurementId.Value))
                .Select(p => new EntityThresholdDto
                {
                    ThresholdAmount = p.Project.ProcurementThreshold,
                    TotalAmount = p.LineItems.Sum(li => li.Quantity * li.UnitPrice),
                });
        }
    }

    public class ProcurementThresholdQueryFilter : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
