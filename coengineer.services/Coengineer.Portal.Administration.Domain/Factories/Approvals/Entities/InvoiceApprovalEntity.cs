using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    internal class InvoiceApprovalEntity : IApprovalEntity
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceApprovalEntity(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new InvoicesCriteriaDto() { Ids = new List<Guid>(entityIds) };
            var searchResults = await _invoiceService.GetInvoicesAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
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
