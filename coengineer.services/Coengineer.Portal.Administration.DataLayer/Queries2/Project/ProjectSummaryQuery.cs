using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectSummaryQuery :
        IDbQuery2<ProjectSummaryDto, ProjectSummaryQueryFilter>
    { }

    public class ProjectSummaryQuery :
        DbQueryBase2<ProjectSummaryDto, ProjectSummaryQueryFilter>,
        IProjectSummaryQuery
    {

        public ProjectSummaryQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Projects.AsNoTracking()
                .Include(p => p.Budgets)
                    .ThenInclude(budget => budget.Task)
                        .ThenInclude(task => task.TimesheetEntries)
                .Include(p => p.Budgets)
                    .ThenInclude(budget => budget.ProcurementItems)
                        .ThenInclude(lineItems => lineItems.Procurement)
                            .ThenInclude(lineItems => lineItems.ApprovalHistories)
                // Filter by Tenant
                .Where(p => p.TenantId == UserContext.TenantId)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    p => _criteria.Id == p.Id)
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    p => _criteria.Ids.Contains(p.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Name),
                    (_criteria.Name, p => p.Name))
                .ConditionalWhere(() => !_criteria.Statuses.IsNullOrEmpty(),
                    p => _criteria.Statuses.Contains(p.Status))
                .ConditionalWhere(() => _criteria.StartDate.HasValue,
                    p => p.StartDate.Value.ToDateOnly() >= _criteria.StartDate)
                .ConditionalWhere(() => _criteria.EndDate.HasValue,
                    p => p.EndDate.Value.ToDateOnly() <= _criteria.EndDate)
                .OrderBy(p => p.Status).ThenBy(p => p.Name)
                .Select(p => new Project
                {
                    Id = p.Id,
                    ClientId = p.ClientId,
                    Description = p.Description,
                    Budgets = p.Budgets,
                    Status = p.Status,
                    TotalContractValue = p.TotalContractValue,
                }).ToList();
            var projectIds = query.Select(p => p.Id);

            var startDate = GetStartDate(_criteria.StartDate);
            var endDate = GetEndDate(_criteria.EndDate);

            var clients = context.Companies.AsNoTracking().ToList();

            var invoices = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(p => p.ApprovalHistories)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    i => projectIds.Contains(i.EntityId))
                // Filter by Tenant
                .Where(i => i.Project.TenantId == UserContext.TenantId)
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    i => i.PaymentDate.HasValue && _criteria.StartDate <= i.PaymentDate && i.PaymentDate <= _criteria.EndDate)
                .Select(i => new Invoice
                {
                    EntityId = i.EntityId,
                    ApprovalHistories = i.ApprovalHistories,
                    Status = i.Status,
                    PaymentDate = i.PaymentDate,
                }).ToList();

            return query.Select(project =>
            {
                var budgets = GetStructuredProjectBudgets(project.Budgets);

                return new ProjectSummaryDto
                {
                    Id = project.Id,
                    Name = project.Name,
                    ClientId = project.ClientId,
                    ClientName = clients.FirstOrDefault(c => c.Id == project.ClientId).Name,
                    Description = project.Description,
                    ContractValue = project.TotalContractValue,
                    BudgetCost = budgets.Sum(b => b.TotalCost),
                    CostToDate = budgets.Sum(b => b.TotalCostToDate),
                    CommittedCosts = budgets.Sum(b => b.TotalCommitted),
                    Status = project.Status,
                    InvoiceProgress = invoices.Where(invoice => invoice.EntityId == project.Id).Any() ?
                    invoices
                        .Where(invoice => invoice.EntityId == project.Id)
                        .Where(invoice => invoice.ApprovalHistories
                            .Where(h =>
                                h.BatchNumber == invoice.ApprovalHistories.Max(a => a.BatchNumber))
                            .OrderByDescending(h => h.CreatedOn)
                            .Take(1)
                            .Any(history => history.EntityStatus == ApprovalStatus.Approved))
                        .Count() / invoices
                            .Where(invoice => invoice.EntityId == project.Id)
                            .Where(invoice => invoice.ApprovalHistories
                                .Where(h =>
                                    h.BatchNumber == invoice.ApprovalHistories.Max(a => a.BatchNumber))
                                .OrderByDescending(h => h.CreatedOn)
                                .Take(1)
                                .Any(history => history.EntityStatus != ApprovalStatus.Rejected ||
                                    history.EntityStatus != ApprovalStatus.Cancelled)).Count() * 100
                    : 0,
                    ContractDate = null,
                    TurnoverDate = null
                };
            }).AsQueryable();
        }

        private DateOnly? GetStartDate(DateOnly? date)
        {
            return date.HasValue ? new DateOnly(date.Value.Year, date.Value.Month, 1) : null;
        }

        private DateOnly? GetEndDate(DateOnly? date)
        {
            return date.HasValue ? new DateOnly(date.Value.Year, date.Value.Month + 1, 1).AddDays(-1) : null;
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

    public class ProjectSummaryQueryFilter : BaseCriteria
    {
        public string Name { get; set; }
        public IEnumerable<ProjectStatus> Statuses { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}