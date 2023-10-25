using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectRevenueQuery :
        IDbQuery2<ProjectRevenueDto, ProjectRevenueQueryFilter>
    { }

    public class ProjectRevenueQuery :
        DbQueryBase2<ProjectRevenueDto, ProjectRevenueQueryFilter>,
        IProjectRevenueQuery
    {

        public ProjectRevenueQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectRevenueDto> BuildQuery()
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

            var startDate = GetStartDate(_criteria.StartDate);
            var endDate = GetEndDate(_criteria.EndDate);

            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    i => projectIds.Contains(i.EntityId))
                .ConditionalWhere(() => _criteria.StartDate.HasValue && _criteria.EndDate.HasValue,
                    i => i.PaymentDate.HasValue && startDate <= i.PaymentDate && i.PaymentDate <= endDate)
                .AsEnumerable();

            var months = DateOnlyUtility.GetYearlyMonthDates(startDate, endDate);

            var revenue = months.Select(month => new ProjectRevenueDto
            {
                Month = month,
                Data = query
                .Where(i => !i.Project.StartDate.HasValue || !i.Project.EndDate.HasValue ||
                    GetStartDate(i.Project.StartDate.Value.ToDateOnly()) <= month.AddDays(15) &&
                    month.AddDays(15) <= GetEndDate(i.Project.EndDate.Value.ToDateOnly()))
                .GroupBy(i => i.EntityId)
                .Select(g => new ProjectRevenueDataDto
                {
                    ProjectId = g.FirstOrDefault().Project.Id,
                    ProjectName = g.FirstOrDefault().Project.Name,
                    Value = g
                    .Where(i => !i.PaymentDate.HasValue ||
                        month <= i.PaymentDate && i.PaymentDate <= month.AddMonths(1).AddDays(-1))
                    .Sum(i => i.LineItems.Sum(item => item.UnitPrice * item.Quantity))
                }).ToList()
            });

            return revenue.AsQueryable();
        }

        private DateOnly? GetStartDate(DateOnly? date)
        {
            return date.HasValue ? new DateOnly(date.Value.Year, date.Value.Month, 1) : null;
        }

        private DateOnly? GetEndDate(DateOnly? date)
        {
            return date.HasValue ? new DateOnly(date.Value.Year, date.Value.Month, 1).AddMonths(1).AddDays(-1) : null;
        }
    }

    public class ProjectRevenueQueryFilter : BaseCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public TimePeriodType? Type { get; set; }

        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}