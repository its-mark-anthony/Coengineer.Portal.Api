using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceListQuery :
        IDbQuery2<InvoiceDto, InvoiceListCriteria>
    { }

    public class InvoiceListQuery :
        DbQueryBase2<InvoiceDto, InvoiceListCriteria>,
        IInvoiceListQuery
    {
        public InvoiceListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<InvoiceDto> BuildQuery()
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
                .WherePropertyExists(_criteria.Statuses,
                    (source => source.Status, targetId => targetId))
                .OrderBy(entity => entity.OrderReference)
                .OrderBy(entity => entity.CreatedOn);

            return query
                .Select(entity => MapToInvoiceDto(entity));
        }

        private static InvoiceDto MapToInvoiceDto(Invoice entity)
        {
            return new InvoiceDto
            {
                Id = entity.Id,
                OrderReference = entity.OrderReference,
                InvoiceNo = entity.InvoiceNo,
                PaymentDate = entity.PaymentDate,
                InvoiceToId = entity.InvoiceToId,
                InvoiceTo = entity.Company?.Name,
                Company = MapToCompanyDto(entity.Company),
                Title = entity.Title,
                Status = entity.Status,
                InvoiceDate = entity.InvoiceDate,
                EntityId = entity.EntityId,
                EntityType = entity.EntityType,
                LineItems = entity.LineItems?
                    .Select(lineItem => MapToInvoiceLineItemDto(lineItem))
                    .ToArray(),
            };
        }

        private static CompanyDto MapToCompanyDto (Company company)
        {
            return company == null ? null : new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
            };
        }

        private static InvoiceLineItemDto MapToInvoiceLineItemDto(InvoiceLineItem lineItem)
        {
            return new InvoiceLineItemDto
            {
                Id = lineItem.Id,
                InvoiceId = lineItem.InvoiceId,
                ItemId = lineItem.ItemId,
                ItemType = lineItem.ItemType,
                Item = lineItem.Item,
                Description = lineItem.Description,
                Quantity = lineItem.Quantity,
                UnitPrice = lineItem.UnitPrice,
                AccountAllocation = lineItem.AccountAllocation,
            };
        }
    }

    public class InvoiceListCriteria : BaseFilterCriteria
    {
        public string OrderReference { get; set; }

        public string InvoiceNo { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }
    }
}
