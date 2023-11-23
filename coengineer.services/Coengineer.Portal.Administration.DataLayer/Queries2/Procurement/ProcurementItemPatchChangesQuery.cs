using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProcurementItemPatchChangesQuery :
        IDbQuery2<ProcurementItemPatchChangesResponse, ProcurementItemPatchChangesQueryFilter>
    { }

    public class ProcurementItemPatchChangesQuery :
        DbQueryBase2<ProcurementItemPatchChangesResponse, ProcurementItemPatchChangesQueryFilter>,
        IProcurementItemPatchChangesQuery
    {
        public ProcurementItemPatchChangesQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProcurementItemPatchChangesResponse> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var procurement = context.Procurements.AsNoTracking()
                .Where(p => p.Id == _criteria.BeforeChangeLineItemData.ProcurementId)
                .FirstOrDefault();

            var procurementLineItem = context.ProcurementLineItems.AsNoTracking()
                .Where(p => p.Id == _criteria.BeforeChangeLineItemData.Id)
                .FirstOrDefault();

            var mailingList = context.Users.AsNoTracking()
                .Where(u => u.Id == procurement.CreatorId)
                .Select(u => u.Email).ToList();

            if (!string.IsNullOrEmpty(procurement.RequestorEmails))
            {
                var requestorMailList = procurement.RequestorEmails
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
                if (requestorMailList.Any())
                    mailingList.AddRange(requestorMailList);
            }

            var budget = context.ProjectBudgets.AsNoTracking()
                .Where(budget => procurementLineItem.ItemId == budget.Id)
                .FirstOrDefault();

            return new List<ProcurementItemPatchChangesResponse>
            {
                new ProcurementItemPatchChangesResponse
                {
                    OrderNo = procurement.OrderNo,
                    LineItem = new ProcurementLineItemDto
                    {
                        Id = procurementLineItem.Id,
                        ProcurementId = procurementLineItem.ProcurementId,
                        ItemId = procurementLineItem.ItemId,
                        ItemType = procurementLineItem.ItemType,
                        Code = $"{budget.Code} - {budget.Name}",
                        Description = procurementLineItem.Description,
                        AccountAllocation = procurementLineItem.AccountAllocation,
                        Quantity = procurementLineItem.Quantity,
                        UnitPrice = procurementLineItem.UnitPrice,
                        Status = procurementLineItem.Status,
                    },
                    ProcessedBy = UserContext.FullName,
                    NotificationEmails = mailingList.Distinct().ToList(),
                    IsStatusChanged = _criteria.BeforeChangeLineItemData.Status != procurementLineItem.Status
                }
            }.AsQueryable();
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

    public class ProcurementItemPatchChangesQueryFilter
    {
        public ProcurementLineItemDto BeforeChangeLineItemData { get; set; }
    }

    public class ProcurementItemPatchChangesResponse
    {
        /* For Notification */
        public string OrderNo { get; set; }
        public ProcurementLineItemDto LineItem { get; set; }
        public string ProcessedBy { get; set; }
        public List<string> NotificationEmails { get; set; }
        public bool IsStatusChanged { get; set; }

        /* Other */
    }
}
