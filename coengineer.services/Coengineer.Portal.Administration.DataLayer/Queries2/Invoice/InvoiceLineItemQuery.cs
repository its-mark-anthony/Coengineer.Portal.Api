using System;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
            var budgets = context.ProjectBudgets
                .AsNoTracking();

            var query = context.InvoiceLineItems
                .Include(lineItem => lineItem.Invoice)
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
                    ItemId = entity.ItemId,
                    ItemType = entity.ItemType,
                    Item = budgets.FirstOrDefault(
                        budget => entity.ItemType == InvoiceItemType.ProjectBudget && 
                        entity.ItemId == budget.Id).Name,
                    Description = entity.Description,
                    Quantity = entity.Quantity,
                    UnitPrice = entity.UnitPrice,
                    AccountAllocation = entity.AccountAllocation,
                });
        }
    }

    public class InvoiceItemListCriteria : BaseFilterCriteria
    {
        public Guid? InvoiceId { get; set; }
    }
}
