using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer;

public interface IInvoiceSummaryQuery :
        IDbQuery2<InvoiceDetailSummaryDto, InvoiceSummaryQueryFilter>
{ }

public class InvoiceSummaryQuery(
    AdministrationDbContext dbContext) :
    DbQueryBase2<InvoiceDetailSummaryDto, InvoiceSummaryQueryFilter>(dbContext),
    IInvoiceSummaryQuery
{
    protected override IQueryable<InvoiceDetailSummaryDto> BuildQuery()
    {
        var context = DbContext as AdministrationDbContext;

        var query = context.Invoices.AsNoTracking()
            .Include(invoice => invoice.LineItems)
                .ThenInclude(invoice => invoice.Item)
            .Include(invoice => invoice.ApprovalHistories)
                .ThenInclude(history => history.ApprovalStatuses)

            .ConditionalWhere(() => _criteria.Id.HasValue,
                invoice => invoice.Id.Equals(_criteria.Id))
            .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                invoice => _criteria.Ids.Contains(invoice.Id))
            .ConditionalWhere(() => _criteria.InvoiceId.HasValue,
                invoice => invoice.Id.Equals(_criteria.InvoiceId.Value));

        return query
            .Select(invoice => new InvoiceDetailSummaryDto()
            {
                Id = invoice.Id,
                OrderReference = invoice.OrderReference,
                InvoiceNo = invoice.InvoiceNo,
                PaymentDate = invoice.PaymentDate,
                InvoiceTo = invoice.InvoiceTo,
                Title = invoice.Title,
                TotalAmount = invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity),

                ApprovalStatus = invoice.ApprovalStatus,
                ApprovalProcessor = new ApprovalProcessorDto()
                {
                    IsPendingOnOthers = false,
                    IsUserView = false,
                    IsUnderMyApproval = true
                }
            });
    }
}

public class InvoiceSummaryQueryFilter : BaseFilterCriteria
{
    public Guid? InvoiceId { get; set; }
}
