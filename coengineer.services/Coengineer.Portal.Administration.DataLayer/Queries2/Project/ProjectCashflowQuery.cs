using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectCashflowQuery :
        IDbQuery2<ProjectCashflowDto, ProjectCashflowQueryFilter>
    { }

    public class ProjectCashflowQuery :
        DbQueryBase2<ProjectCashflowDto, ProjectCashflowQueryFilter>,
        IProjectCashflowQuery
    {

        public ProjectCashflowQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectCashflowDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            // Can be filtered by project selected
            var projects = context.Projects.AsNoTracking()
                .Include(p => p.Budgets)
                // Filter by Tenant and Company
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .Where(p => p.Status == ProjectStatus.Open)
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    p => _criteria.ProjectIds.Contains(p.Id))
                .Select(p => new Project
                {
                    Id = p.Id,
                    Budgets = p.Budgets,
                }).ToList();

            var projectIds = projects.Select(p => p.Id);

            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    i => projectIds.Contains(i.EntityId))
                // Filter by Tenant and Company
                .Where(i => i.Project.TenantId == UserContext.TenantId && i.Project.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    i => i.PaymentDate.HasValue && _criteria.StartDate <= i.PaymentDate && i.PaymentDate <= _criteria.EndDate)
                .Select(i => new Invoice
                {
                    Status = i.Status,
                    PaymentDate = i.PaymentDate,
                    LineItems = i.LineItems,
                }).ToList();

            var procurements = context.Procurements.AsNoTracking()
                .Include(p => p.Project)
                .Include(p => p.LineItems)
                .Include(p => p.ApprovalHistories)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    p => projectIds.Contains(p.EntityId))
                // Filter by Tenant and Company
                .Where(p => p.Project.TenantId == UserContext.TenantId && p.Project.CompanyId == UserContext.CompanyId)
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    p => _criteria.StartDate <= p.OrderDate && p.OrderDate <= _criteria.EndDate)
                .Select(p => new Procurement
                {
                    ApprovalHistories = p.ApprovalHistories,
                    LineItems = p.LineItems,
                }).ToList();

            var entity = new ProjectCashflowDto()
            {
                Overdue = query
                    .Where(invoice => invoice.Status != InvoiceStatus.Paid &&
                        invoice.PaymentDate != null && invoice.PaymentDate.Value <= DateOnly.FromDateTime(DateTime.Now))
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                IncomeToDate = query
                    .Where(invoice => invoice.Status == InvoiceStatus.Paid)
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                RemainingIncome = query
                    .Where(invoice => invoice.Status != InvoiceStatus.Paid)
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                CostToDate = procurements
                    .Where(p => p.ApprovalHistories
                        .Where(h =>
                            h.BatchNumber == p.ApprovalHistories.Max(a => a.BatchNumber))
                        .OrderByDescending(h => h.CreatedOn)
                        .Take(1)
                        .Any(history => history.EntityStatus == ApprovalStatus.Approved))
                    .Sum(p => p.LineItems.Sum(i => i.UnitPrice * i.Quantity)),
                CostRemaining = procurements
                    .Where(p => p.ApprovalHistories
                        .Where(h =>
                            h.BatchNumber == p.ApprovalHistories.Max(a => a.BatchNumber))
                        .OrderByDescending(h => h.CreatedOn)
                        .Take(1)
                        .Any(history => history.EntityStatus == ApprovalStatus.WaitingForApproval ||
                             history.EntityStatus == ApprovalStatus.Drafted))
                    .Sum(p => p.LineItems.Sum(i => i.UnitPrice * i.Quantity)),
                PortfolioValue = projects.Sum(p => p.Budgets.Where(b => b.Type == BudgetType.Labor).Sum(b => b.SellRate * b.Value))
            };

            return new List<ProjectCashflowDto>() { entity }.AsQueryable();
        }
    }

    public class ProjectCashflowQueryFilter
    {
       public List<Guid> ProjectIds { get; set; }
       public DateOnly? StartDate { get; set; }
       public DateOnly? EndDate { get; set; }
    }
}