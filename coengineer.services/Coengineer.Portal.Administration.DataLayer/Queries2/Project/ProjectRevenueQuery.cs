using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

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

            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .ConditionalWhere(() => !projectIds.IsNullOrEmpty(),
                    i => projectIds.Contains(i.EntityId));

            var months = DateOnlyUtility.GetYearlyMonthDates();

            var revenue = months.Select(month => new ProjectRevenueDto
            {
                Month = month,
                Data = query.GroupBy(i => i.EntityId).Select(g => new ProjectRevenueDataDto
                {
                    ProjectId = g.FirstOrDefault().Project.Id,
                    ProjectName = g.FirstOrDefault().Project.Name,
                    Value = g.Sum(i => i.LineItems.Sum(item => item.UnitPrice * item.Quantity))
                }).ToList()
            });

            return revenue.AsQueryable();
        }
    }

    public class ProjectRevenueQueryFilter : BaseFilterCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public TimePeriodType? Type { get; set; }
    }
}