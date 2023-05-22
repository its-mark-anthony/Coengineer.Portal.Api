using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using iText.Layout.Element;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceLineItemQuery :
        IDbQuery2<InvoiceLineItemDto, InvoiceItemListCriteria>
    { }

    public class InvoiceLineItemQuery :
        DbQueryBase2<InvoiceLineItemDto, InvoiceItemListCriteria>,
        IInvoiceLineItemQuery
    {
        public InvoiceLineItemQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }


        protected override IQueryable<InvoiceLineItemDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.InvoiceLineItems
                .Include(lineItem => lineItem.Invoice)
                .Include(lineItem => lineItem.Item)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    lineItem => lineItem.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.InvoiceId.HasValue,
                    lineItem => lineItem.InvoiceId.Equals(_criteria.InvoiceId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .AsNoTracking();

            return query
                .Select(entity => new InvoiceLineItemDto
                {
                    Id = entity.Id,
                    InvoiceId = entity.InvoiceId,
                    Item = ProjectBudgetMapping.MapToProjectBudgetDto(entity.Item),
                    ItemId = entity.ItemId,
                    ItemType = entity.ItemType,
                    Description = entity.Description,
                    Quantity = entity.Quantity,
                    UnitPrice = entity.UnitPrice,
                    AccountAllocation = entity.AccountAllocation,
                    OtherItem = entity.OtherItem
                });
        }
    }

    public class InvoiceItemListCriteria : BaseFilterCriteria
    {
        public Guid? InvoiceId { get; set; }
    }
}
