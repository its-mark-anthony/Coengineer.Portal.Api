using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceStatusQuery :
        IDbQuery2<Invoice, InvoiceStatusQueryCriteria>
    { }

    public class InvoiceStatusQuery :
        DbQueryBase2<Invoice, InvoiceStatusQueryCriteria>,
        IInvoiceStatusQuery
    {
        public InvoiceStatusQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {  }

        protected override IQueryable<Invoice> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Invoices.AsNoTracking()
                .Include(invoice => invoice.Project)
                .Include(invoice => invoice.Vendor)
                .Include(invoice => invoice.LineItems)
                .Include(invoice => invoice.ApprovalHistories)
                    .ThenInclude(history => history.ApprovalStatuses)
                .Include(invoice => invoice.StatusHistories)
                .Where(invoice => invoice.Id.Equals(_criteria.Id.Value));

            return query.Select(p => new Invoice
            {
                Id = p.Id,
                EntityId = p.EntityId,
                LineItems = p.LineItems,
                ApprovalHistories = p.ApprovalHistories,
                StatusHistories = p.StatusHistories,
                Project = p.Project,
                // Notification
                InvoiceNo = p.InvoiceNo,
                OrderReference = p.OrderReference,
                Title = p.Title,
                InvoiceDate = p.InvoiceDate,
                PaymentDate = p.PaymentDate,
                InvoiceTo = p.InvoiceTo,
                Vendor = p.Vendor,
            });
        }
    }

    public class InvoiceStatusQueryCriteria : BaseFilterCriteria
    {
        public Guid InvoiceId { get; set; }
    }
}
