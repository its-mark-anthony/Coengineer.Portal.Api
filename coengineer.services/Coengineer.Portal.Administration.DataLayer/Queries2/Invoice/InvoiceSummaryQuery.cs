using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceSummaryQuery :
        IDbQuery2<InvoiceDetailSummaryDto, InvoiceSummaryQueryFilter>
    { }

    public class InvoiceSummaryQuery :
        DbQueryBase2<InvoiceDetailSummaryDto, InvoiceSummaryQueryFilter>,
        IInvoiceSummaryQuery
    {
        public InvoiceSummaryQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<InvoiceDetailSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Invoices.AsNoTracking()
                .Include(invoice => invoice.Project)
                .Include(invoice => invoice.LineItems)
                    .ThenInclude(invoice => invoice.Item)
                .Include(invoice => invoice.ApprovalHistories)
                    .ThenInclude(history => history.ApprovalStatuses)
                .Include(invoice => invoice.Contact)
                .Include(invoice => invoice.Vendor)
                .Include(invoice => invoice.Attachments)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.InvoiceId.HasValue,
                    invoice => invoice.Id.Equals(_criteria.InvoiceId.Value));

            return query
                .Select(entity => new InvoiceDetailSummaryDto()
                {
                    TotalAmount = entity.LineItems.Sum(item => item.UnitPrice * item.Quantity)
                });
        }
    }

    public class InvoiceSummaryQueryFilter : BaseFilterCriteria
    {
        public Guid? InvoiceId { get; set; }
    }
}
