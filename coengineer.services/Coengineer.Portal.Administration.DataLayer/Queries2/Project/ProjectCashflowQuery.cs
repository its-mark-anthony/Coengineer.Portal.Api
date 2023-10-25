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
            var projectIds = context.Projects.AsNoTracking()
                // Filter by Tenant and Company
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .Where(p => p.Status == ProjectStatus.Open)
                .ConditionalWhere(() => !_criteria.ProjectIds.IsNullOrEmpty(),
                    p => _criteria.ProjectIds.Contains(p.Id))
                .Select(p => p.Id);

            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    i => projectIds.Contains(i.EntityId))
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    i => i.PaymentDate.HasValue && _criteria.StartDate <= i.PaymentDate && i.PaymentDate <= _criteria.EndDate);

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
                    .Sum(invoice => invoice.LineItems.Sum(item => item.UnitPrice * item.Quantity))
            };

            return new List<ProjectCashflowDto>() { entity }.AsQueryable();
        }
    }

    public class ProjectCashflowQueryFilter : BaseFilterCriteria
    {
       public List<Guid> ProjectIds { get; set; }
       public DateOnly? StartDate { get; set; }
       public DateOnly? EndDate { get; set; }
    }
}