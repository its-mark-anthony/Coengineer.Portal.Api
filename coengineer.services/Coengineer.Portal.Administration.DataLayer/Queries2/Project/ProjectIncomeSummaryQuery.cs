using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectIncomeSummaryQuery :
        IDbQuery2<ProjectIncomeSummaryDto, ProjectIncomeSummaryQueryFilter>
    { }

    public class ProjectIncomeSummaryQuery :
        DbQueryBase2<ProjectIncomeSummaryDto, ProjectIncomeSummaryQueryFilter>,
        IProjectIncomeSummaryQuery
    {

        public ProjectIncomeSummaryQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectIncomeSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .Include(i => i.ApprovalHistories)
                    .ThenInclude(h => h.ApprovalStatuses)
                .Where(i => i.EntityId == _criteria.ProjectId)
                .ConditionalWhere(() => _criteria.Year.HasValue,
                    i => (i.InvoiceDate.Value.Year == _criteria.Year.Value) ||
                    (i.InvoiceDate.Value.Year == _criteria.Year.Value - 1)) // Previous year
                .Select(i => new Invoice
                {
                    Id = i.Id,
                    Forecast = i.Forecast,
                    InvoiceDate = i.InvoiceDate,
                    LineItems = i.LineItems,
                    ApprovalHistories = i.ApprovalHistories,
                }).AsEnumerable();

            var monthsDateRange = MonthlyTypeUtility.GetYearDateRanges(_criteria.Year);
            var previousYearMonthsDateRange = MonthlyTypeUtility.GetYearDateRanges(_criteria.Year - 1);

            var categories = new List<IncomeValueType>() { IncomeValueType.Forecast, IncomeValueType.Invoiced };
            var revenue = monthsDateRange.Select(month => new ProjectIncomeSummaryDto
            {
                Month = month.StartDate.Value,
                Data = categories.Select(c => new ProjectIncomeSummaryDataDto
                {
                    Type = c,
                    Name = $"{c.ToFormattedString()} ({month.StartDate.Value.Year})",
                    Value = query
                    .Where(i => (c == IncomeValueType.Forecast) || GetInvoicedStatus(i.ApprovalStatus))
                    .Where(i => !i.InvoiceDate.HasValue || (month.StartDate <= i.InvoiceDate && i.InvoiceDate <= month.EndDate))
                    .Sum(i => (c == IncomeValueType.Forecast) ?
                        i.Forecast ?? i.LineItems.Sum(item => item.UnitPrice * item.Quantity) :
                        i.LineItems.Sum(item => item.UnitPrice * item.Quantity))
                }).ToList()
            });

            var previousYearForecast = previousYearMonthsDateRange.Select(month => new ProjectIncomeSummaryDto
            {
                Month = month.StartDate.Value,
                Data = [new ProjectIncomeSummaryDataDto
                {
                    Type = IncomeValueType.PreviousYearForecast,
                    Name = $"Forecast ({month.StartDate.Value.Year})",
                    Value = query
                    .Where(i => !i.InvoiceDate.HasValue || (month.StartDate <= i.InvoiceDate && i.InvoiceDate <= month.EndDate))
                    .Sum(i => i.Forecast ?? i.LineItems.Sum(item => item.UnitPrice * item.Quantity))
                }]
            });

            revenue = revenue.Concat(previousYearForecast);

            return revenue.AsQueryable();
        }

        private bool GetInvoicedStatus(ApprovalStatus status)
        {
            return status == ApprovalStatus.Approved || status == ApprovalStatus.WaitingForApproval;
        }
    }

    public class ProjectIncomeSummaryQueryFilter : BaseCriteria
    {
        public Guid ProjectId { get; set; }
        public int? Year { get; set; } = DateTime.Now.Year;
    }
}