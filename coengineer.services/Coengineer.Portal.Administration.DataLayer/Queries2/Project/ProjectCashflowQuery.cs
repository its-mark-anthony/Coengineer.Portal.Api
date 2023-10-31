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
                    .ThenInclude(budget => budget.Task)
                        .ThenInclude(task => task.TimesheetEntries)
                .Include(p => p.Budgets)
                    .ThenInclude(budget => budget.ProcurementItems)
                        .ThenInclude(lineItems => lineItems.Procurement)
                            .ThenInclude(lineItems => lineItems.ApprovalHistories)
                // Filter by Tenant and Company
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .Where(p => p.Status == ProjectStatus.Open)
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    p => _criteria.ProjectIds.Contains(p.Id))
                .Select(p => new Project
                {
                    Id = p.Id,
                    Budgets = p.Budgets,
                    TotalContractValue = p.TotalContractValue,
                }).ToList();

            var budgets = projects.SelectMany(p => GetStructuredProjectBudgets(p.Budgets));

            var projectIds = projects.Select(p => p.Id);

            var invoices = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .Include(i => i.ApprovalHistories)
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
                    ApprovalHistories = i.ApprovalHistories,
                }).ToList();

            var entity = new ProjectCashflowQueryResult()
            {
                Overdue = invoices
                    .Where(invoice => invoice.ApprovalHistories
                            .Where(h =>
                                h.BatchNumber == invoice.ApprovalHistories.Max(a => a.BatchNumber))
                            .OrderByDescending(h => h.CreatedOn)
                            .Take(1)
                            .Any(history => history.EntityStatus == ApprovalStatus.WaitingForApproval ||
                                history.EntityStatus == ApprovalStatus.Drafted || history.EntityStatus == ApprovalStatus.Reopened))
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                IncomeToDate = invoices
                    .Where(invoice => invoice.ApprovalHistories
                            .Where(h =>
                                h.BatchNumber == invoice.ApprovalHistories.Max(a => a.BatchNumber))
                            .OrderByDescending(h => h.CreatedOn)
                            .Take(1)
                            .Any(history => history.EntityStatus == ApprovalStatus.Approved))
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                PortfolioValue = projects.Sum(p => p.TotalContractValue).GetValueOrDefault(0M),
                BudgetCostLabor = budgets.Where(b => b.Type == BudgetType.Labor).Sum(b => b.TotalCost),
                BudgetCostMaterial = budgets.Where(b => b.Type == BudgetType.Material).Sum(b => b.TotalCost),
                BudgetValueLabor = budgets.Where(b => b.Type == BudgetType.Labor).Sum(b => b.TotalCostToDate),
                BudgetValueMaterial = budgets.Where(b => b.Type == BudgetType.Material).Sum(b => b.TotalCommitted + b.TotalActual),
            };

            return new List<ProjectCashflowDto>() { new ProjectCashflowDto
            {
                // Sum of all the invoices with Approved Status
                IncomeToDate = entity.IncomeToDate,

                // Sum of Total Contract Value from project overview
                PortfolioValue = entity.PortfolioValue,

                // Sum of Budget Cost from Budget Material and Labour
                BudgetCost = entity.BudgetCostLabor + entity.BudgetCostMaterial,

                // Sum of Committed Cost + Actual Cost
                // Note: This was obtained from Budget side
                CostToDate = entity.BudgetValueLabor + entity.BudgetValueMaterial,

                // Sum of all the invoices not yet approved
                Overdue = entity.Overdue,
            }}.AsQueryable();
        }

        private List<ProjectBudgetDto> GetStructuredProjectBudgets(ICollection<ProjectBudget> budgets)
        {
            // Create the tree structure of the budgets obtained
            var budgetsTreeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                budget => ProjectBudgetMapping.MapToProjectBudgetDto(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            return new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(budgetsTreeBuilder)
                    .TransformTreeNodes(budgets?.ToList())
                    .ToList();
        }
    }

    public class ProjectCashflowQueryFilter
    {
       public List<Guid> ProjectIds { get; set; }
       public DateOnly? StartDate { get; set; }
       public DateOnly? EndDate { get; set; }
    }

    public class ProjectCashflowQueryResult
    {
        public decimal Overdue { get; set; }
        public decimal IncomeToDate { get; set; }
        public decimal PortfolioValue { get; set; }
        public decimal BudgetCostLabor { get; set; }
        public decimal BudgetCostMaterial { get; set; }
        public decimal BudgetValueLabor { get; set; }
        public decimal BudgetValueMaterial { get; set; }
    }
}