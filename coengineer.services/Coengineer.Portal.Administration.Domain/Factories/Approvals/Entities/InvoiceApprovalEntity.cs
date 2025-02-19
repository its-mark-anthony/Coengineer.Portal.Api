using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    internal class InvoiceApprovalEntity : IApprovalEntity
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceApprovalEntity(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds, bool showApprovalHistory = true)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new InvoicesCriteriaDto() { Ids = [.. entityIds] };
            if (showApprovalHistory) {
                var searchData = await _invoiceService.GetInvoicesAsync(entityRequest);
                return searchData?.Data as IEnumerable<TEntity>;
            }

            // Of course by default, we want to only dipslay the needed items
            var summaryRecords = await _invoiceService.GetInvoiceByIdsAsync(entityIds.ToList());
            return summaryRecords?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var invoice = await _invoiceService.GetInvoiceAsync(entityId, false);

            if (invoice.Data != null &&
                !invoice.Data.LineItems.IsNullOrEmpty()) return true;

            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var invoice = await _invoiceService.GetInvoiceAsync(entityId, false);
            return invoice?.Data?.EntityId ?? Guid.Empty;
        }

        public async Task<EntityThresholdDto> CheckEntityAutoApproveAsync(Guid entityId)
        {
            var thresholdInfo = await _invoiceService.CheckInvoiceThresholdAsync(entityId);
            return thresholdInfo?.Data;
        }
    }
}
