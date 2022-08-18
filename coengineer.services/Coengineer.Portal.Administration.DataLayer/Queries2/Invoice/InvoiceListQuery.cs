using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IInvoiceListQuery :
        IDbQuery2<InvoiceDto, InvoiceListCriteria>
    { }

    public class InvoiceListQuery :
        DbQueryBase2<InvoiceDto, InvoiceListCriteria>,
        IInvoiceListQuery
    {
        public InvoiceListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<InvoiceDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);

            var query = context.Invoices
                .AsNoTracking()
                .Include(invoice => invoice.LineItems)
                .Include(invoice => invoice.ApprovalHistories)
                .Include(invoice => invoice.EntityModuleApprovalPaths)
                .Include(invoice => invoice.Contact)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    invoice => invoice.Id.Equals(_criteria.Id))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OrderReference) ||
                    !string.IsNullOrWhiteSpace(_criteria.Title) ||
                    !string.IsNullOrWhiteSpace(_criteria.InvoiceNo) ||
                    !string.IsNullOrWhiteSpace(_criteria.InvoiceTo),
                    (_criteria.OrderReference, invoice => invoice.OrderReference),
                    (_criteria.Title, invoice => invoice.Title),
                    (_criteria.InvoiceNo, invoice => invoice.InvoiceNo),
                    (_criteria.InvoiceTo, invoice => invoice.InvoiceTo))
                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    invoice => invoice.EntityId.Equals(_criteria.EntityId.Value))
                .ConditionalWhere(() => _criteria.PaymentDate.HasValue,
                    invoice => invoice.PaymentDate.Equals(_criteria.PaymentDate.Value))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    invoice => invoice.EntityType.Equals(_criteria.EntityType.Value))
                .WherePropertyExists(_criteria.Statuses,
                    (source => source.Status, targetId => targetId))
                .OrderBy(entity => entity.OrderReference)
                .OrderBy(entity => entity.CreatedOn);

            var currentUserApprover = context.Approvers
                .AsNoTracking()
                .FirstOrDefault(entity => entity.UserId.Equals(UserContext.UserId));

            var currentUserApprovalPath = context.ApprovalPaths
                .AsNoTracking()
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == UserContext.UserId))
                .AsEnumerable();

            return query
                .Select(entity => InvoiceMapping.MapToInvoiceDto(
                    entity, currentUserApprover, currentUserApprovalPath));
        }
    }

    public class InvoiceListCriteria : BaseFilterCriteria
    {
        public bool IncludeDetails { get; set; }

        public string OrderReference { get; set; }

        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? PaymentDate { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }
    }
}
