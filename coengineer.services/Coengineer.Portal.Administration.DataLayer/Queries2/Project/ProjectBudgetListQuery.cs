using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectBudgetListQuery :
        IDbQuery2<ProjectBudget, ProjectBudgetListCriteria>
    { }

    public class ProjectBudgetListQuery :
        DbQueryBase2<ProjectBudget, ProjectBudgetListCriteria>,
        IProjectBudgetListQuery
    {
        public ProjectBudgetListQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ProjectBudget> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var projectIds = context.Projects.AsNoTracking()
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .Select(p => p.Id);

            var query = context.ProjectBudgets.AsNoTracking()
                .Include(budget => budget.ParentBudget)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.ParentTask)
                .Include(budget => budget.Task)
                    .ThenInclude(task => task.TimesheetEntries)
                        .ThenInclude(entry => entry.TimesheetDaily)
                            .ThenInclude(daily => daily.Timesheet)
                                .ThenInclude(lineItems => lineItems.ApprovalHistories)
                .Include(budget => budget.ProcurementItems)
                    .ThenInclude(lineItems => lineItems.Procurement)
                        .ThenInclude(lineItems => lineItems.ApprovalHistories)
                .Where(budget => projectIds.Contains(budget.ProjectId))
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    budget => budget.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    budget => budget.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Name),
                    budget => budget.Name.Equals(_criteria.Name))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Code),
                    budget => budget.Code.Equals(_criteria.Code))
                .ConditionalWhere(() => _criteria.Type.HasValue,
                    budget => budget.Type.Equals(_criteria.Type.Value));

            return query.Select(pb => new ProjectBudget
            {
                Id = pb.Id,
                Code = pb.Code,
                Name = pb.Name,
                DisplayOrder = pb.DisplayOrder,
                AllowTimeEntry = pb.AllowTimeEntry,
                CostRate = pb.CostRate,
                SellRate = pb.SellRate,
                Forecast = pb.Forecast,
                Value = pb.Value,
                ParentBudgetId = pb.ParentBudgetId,
                ProjectId = pb.ProjectId,
                Type = pb.Type,

                ParentBudget = pb.ParentBudget,
                Project = pb.Project,
                Task = pb.Task,
                ProcurementItems = pb.ProcurementItems
            });
        }
    }

    public class ProjectBudgetListCriteria : BaseCriteria
    {
        public string Name { get; set; }
        public string Code { get; set; }

        public BudgetType? Type { get; set; }
        public Guid? ProjectId { get; set; }
        public Guid? BudgetId { get; set; }
    }
}
