using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceSummaryQuery :
        IDbQuery2<InvoiceSummaryDto, InvoiceSummaryCriteria>
    { }

    public class InvoiceSummaryQuery :
        DbQueryBase2<InvoiceSummaryDto, InvoiceSummaryCriteria>,
        IInvoiceSummaryQuery
    {
        public InvoiceSummaryQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<InvoiceSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Invoices
                .Include(invoice => invoice.LineItems)
                .Include(invoice => invoice.Company)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OrderReference) ||
                    !string.IsNullOrWhiteSpace(_criteria.InvoiceNo),
                    (_criteria.OrderReference, invoice => invoice.OrderReference),
                    (_criteria.InvoiceNo, invoice => invoice.InvoiceNo))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    invoice => invoice.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    invoice => invoice.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId))
                .WherePropertyExists(_criteria.Statuses,
                    (source => source.Status, targetId => targetId))
                .OrderBy(entity => entity.OrderReference)
                .OrderBy(entity => entity.CreatedOn);

            return query
                .Select(entity => new InvoiceSummaryDto
                {
                    Id = entity.Id,
                    OrderReference = entity.OrderReference,
                    InvoiceNo = entity.InvoiceNo,
                    PaymentDate = entity.PaymentDate,
                    InvoiceToId = entity.InvoiceToId,
                    InvoiceTo = entity.Company.Name,
                    Title = entity.Title,
                    Status = entity.Status,
                    EntityId = entity.EntityId,
                    EntityType = entity.EntityType,
                });
        }
    }

    public class InvoiceSummaryCriteria : BaseFilterCriteria
    {
        public string OrderReference { get; set; }

        public string InvoiceNo { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }
    }
}
