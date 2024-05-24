using System;
using System.Linq;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceThresholdQuery :
        IDbQuery2<EntityThresholdDto, InvoiceThresholdQueryFilter>
    { }

    public class InvoiceThresholdQuery(
        AdministrationDbContext dbContext) :
        DbQueryBase2<EntityThresholdDto, InvoiceThresholdQueryFilter>(dbContext),
        IInvoiceThresholdQuery
    {
        protected override IQueryable<EntityThresholdDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            return context.Invoices.AsNoTracking()
                .Include(procurement => procurement.Project)
                .Include(procurement => procurement.LineItems)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.InvoiceId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.InvoiceId.Value))
                .Select(p => new EntityThresholdDto
                {
                    ThresholdAmount = p.Project.InvoiceThreshold,
                    TotalAmount = p.LineItems.Sum(li => li.Quantity * li.UnitPrice),
                });
        }
    }

    public class InvoiceThresholdQueryFilter : BaseFilterCriteria
    {
        public Guid? InvoiceId { get; set; }
    }
}
