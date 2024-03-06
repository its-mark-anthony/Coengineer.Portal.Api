using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectInvoiceSummaryQuery :
        IDbQuery2<ProjectInvoiceSummaryDto, ProjectInvoiceSummaryQueryFilter>
    { }

    public class ProjectInvoiceSummaryQuery :
        DbQueryBase2<ProjectInvoiceSummaryDto, ProjectInvoiceSummaryQueryFilter>,
        IProjectInvoiceSummaryQuery
    {

        public ProjectInvoiceSummaryQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectInvoiceSummaryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var projects = context.Projects.AsNoTracking()
                .Where(p => p.TenantId == UserContext.TenantId && p.Id == _criteria.ProjectId)
                .Select(p => new Project
                {
                    Id = p.Id,
                    TotalContractValue = p.TotalContractValue,
                    ContractValue = p.ContractValue,
                    Retention = p.Retention,
                }).AsEnumerable();

            var query = context.Invoices.AsNoTracking()
                .Include(i => i.Project)
                .Include(i => i.LineItems)
                    .ThenInclude(i => i.Item)
                .Include(i => i.ApprovalHistories)
                    .ThenInclude(h => h.ApprovalStatuses)
                .Where(i => projects.Select(p => p.Id).Contains(i.EntityId))
                .Select(i => new Invoice
                {
                    Id = i.Id,
                    Retention = i.Retention,
                    LineItems = i.LineItems,
                    ApprovalHistories = i.ApprovalHistories,
                });

            var raisedInvoiceStatus = new List<ApprovalStatus> { 
                ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved };

            var draftedInvoiceStatus = new List<ApprovalStatus> {
                ApprovalStatus.Drafted, ApprovalStatus.Reopened };

            return new List<ProjectInvoiceSummaryDto>()
            {
                new ProjectInvoiceSummaryDto
                {
                    OriginalContractValue = projects.Sum(p => p.ContractValue) ?? 0M,
                    Variations = projects.Sum(p => p.Variation) ?? 0M,
                    AdjustedContractValue = projects.Sum(p => p.TotalContractValue) ?? 0M,
                    MaxRetention = projects.Sum(p => p.Retention) ?? 0M,
                    InvoiceToDate = query.Where(i => raisedInvoiceStatus
                            .Contains(i.ApprovalHistories.Where(h => h.BatchNumber == i.ApprovalHistories.Max(ah => ah.BatchNumber))
                            .OrderByDescending(h => h.CreatedOn).Take(1).FirstOrDefault().EntityStatus))
                        .Sum(i => i.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                    RemainingForInvoice = query.Where(i => draftedInvoiceStatus
                            .Contains(i.ApprovalHistories.Where(h => h.BatchNumber == i.ApprovalHistories.Max(ah => ah.BatchNumber))
                            .OrderByDescending(h => h.CreatedOn).Take(1).FirstOrDefault().EntityStatus))
                        .Sum(i => i.LineItems.Sum(item => item.UnitPrice * item.Quantity)),
                    RetainedAmount = query.Sum(i => i.Retention) ?? 0M,
                }
            }.AsQueryable();
        }
    }

    public class ProjectInvoiceSummaryQueryFilter : BaseCriteria
    {
        public Guid ProjectId { get; set; }
    }
}