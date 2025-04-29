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
            var queryProjects = context.Projects.AsNoTracking()
                // Filter by Tenant and Company
                .Where(p => p.TenantId == UserContext.TenantId && p.CompanyId == UserContext.CompanyId)
                .Where(p => p.Status != ProjectStatus.Closed);

            var filteredProjects = _criteria.ProjectIds ?? new List<Guid>();
            if (_criteria.ShowFavoriteProjectsData.HasValue &&
                _criteria.ShowFavoriteProjectsData.Value)
            {
                // Filter by Favorites
                var projectUserFavorites = context.ProjectUserFavorites.AsNoTracking()
                    .Where(entity => entity.UserId == UserContext.UserId)
                    .Select(entity => entity.ProjectId);

                filteredProjects.AddRange(projectUserFavorites);
                filteredProjects = filteredProjects.Distinct().ToList();
            }
            else if (_criteria.ProjectIds.IsNullOrEmpty())
            {
                // Show all project data
                filteredProjects.AddRange(queryProjects.Select(p => p.Id));
            }

            var dateRanges = new List<DateOnlyRange>();
            if (!_criteria.TargetMonths.IsNullOrEmpty())
                dateRanges = MonthlyTypeUtility.ConvertToDateOnlyRanges(_criteria.TargetMonths);

            // Filter projects if within the year
            int targetYear = _criteria.Year ?? DateTime.Now.Year;
            var projects = queryProjects
                 .Where(p => filteredProjects.Contains(p.Id))
                 .AsEnumerable()
                 .Where(p => (!p.EndDate.HasValue && (p.StartDate ?? p.CreatedOn).ToDateOnly().Year == targetYear)
                     || (p.EndDate.HasValue && targetYear >= (p.StartDate ?? p.CreatedOn).ToDateOnly().Year
                        && targetYear <= p.EndDate.Value.ToDateOnly().Year));
            var projectIds = projects.Select(p => p.Id).ToList();

            var invoices = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
               .Include(i => i.ApprovalHistories)
                    .ThenInclude(h => h.ApprovalStatuses)
                .Where(i => projectIds.Contains(i.EntityId))
                .ToList();

            var invoiceProjectIds = invoices.Select(i => i.EntityId);

            var monthsDateRange = MonthlyTypeUtility.GetYearDateRanges(_criteria.Year);
            var revenue = monthsDateRange.Select(month => new ProjectRevenueDto
            {
                Month = month.StartDate.Value,
                Data = projects
                .Where(p => _criteria.ProjectIds.Any() || invoiceProjectIds.Contains(p.Id))
                .Select(p => new ProjectRevenueDataDto
                {
                    ProjectId = p.Id,
                    ProjectName = p.Name,
                    Value = invoices
                        .Where(i => i.EntityId == p.Id && GetInvoicedStatus(i.ApprovalStatus))
                        .Where(i => !p.StartDate.HasValue || !p.EndDate.HasValue ||
                            GetStartDate(p.StartDate.Value.ToDateOnly()) <= month.StartDate.Value.AddDays(15) &&
                            month.StartDate.Value.AddDays(15) <= GetEndDate(p.EndDate.Value.ToDateOnly()))
                        .Where(i => i.InvoiceDate.HasValue && (month.StartDate <= i.InvoiceDate && i.InvoiceDate <= month.EndDate))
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

        private bool GetInvoicedStatus(ApprovalStatus status)
        {
            return status == ApprovalStatus.Approved || status == ApprovalStatus.WaitingForApproval;
        }
    }

    public class ProjectRevenueQueryFilter : BaseCriteria
    {
        public List<Guid> ProjectIds { get; set; }
        public List<MonthlyType> TargetMonths { get; set; }
        public bool? ShowFavoriteProjectsData { get; set; }
        public int? Year { get; set; }
    }
}