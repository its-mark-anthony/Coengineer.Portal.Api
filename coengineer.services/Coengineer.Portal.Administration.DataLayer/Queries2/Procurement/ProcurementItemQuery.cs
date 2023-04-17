using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementItemQuery :
        IDbQuery2<ProcurementLineItemDto, ProcurementItemListCriteria>
    { }

    public class ProcurementItemQuery :
        DbQueryBase2<ProcurementLineItemDto, ProcurementItemListCriteria>,
        IProcurementItemQuery
    {
        public ProcurementItemQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementLineItemDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.ProcurementLineItems
                .Include(lineItem => lineItem.Procurement)
                    .ThenInclude(lineItem => lineItem.ApprovalHistories)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    lineItem => lineItem.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProcurementId.HasValue,
                    lineItem => lineItem.ProcurementId.Equals(_criteria.ProcurementId.Value))
                .WherePropertyExists(_criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .AsNoTracking();

            var budgets = context.ProjectBudgets
                .AsNoTracking()
                .Where(budget => query.Any(lineItem => lineItem.ItemId == budget.Id))
                .ToList();

            return query
                .OrderBy(entity => entity.CreatedOn)
                .Select(entity => new ProcurementLineItemDto
                {
                    Id = entity.Id,
                    ProcurementId = entity.ProcurementId,
                    ItemId = entity.ItemId,
                    ItemType = entity.ItemType,
                    Code = GetCode(budgets, entity),
                    Description = entity.Description,
                    AccountAllocation = entity.AccountAllocation,
                    Quantity = entity.Quantity,
                    UnitPrice = entity.UnitPrice,
                    Status = entity.Status,
                });
        }

        private static string GetCode(List<ProjectBudget> projectBudgets, ProcurementLineItem lineItem)
        {
            var code = string.Empty;

            if (lineItem.ItemType == ProcurementItemType.ProjectBudget)
            {
                var budgets = projectBudgets?.Where(budget => budget.Id == lineItem.ItemId);
                if (!budgets.IsNullOrEmpty())
                    code = $"{budgets.FirstOrDefault().Code} - {budgets.FirstOrDefault().Name}";
            }

            return code;
        }
    }

    public class ProcurementItemListCriteria : BaseFilterCriteria
    {
        public Guid? ProcurementId { get; set; }
    }
}
