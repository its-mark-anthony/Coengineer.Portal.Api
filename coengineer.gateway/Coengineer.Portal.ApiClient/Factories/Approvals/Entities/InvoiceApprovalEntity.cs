using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal class InvoiceApprovalEntity : IApprovalEntity
    {
        private readonly IApiInvoiceService _apiInvoiceService;

        public InvoiceApprovalEntity(IApiInvoiceService apiInvoiceService)
        {
            _apiInvoiceService = apiInvoiceService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new InvoicesCriteriaDto() { Ids = new List<Guid>(entityIds) };
            var searchResults = await _apiInvoiceService.GetInvoicesAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var invoice = await _apiInvoiceService.GetInvoiceAsync(entityId);

            if (invoice.Data != null &&
                !invoice.Data.LineItems.IsNullOrEmpty()) return true;

            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var invoice = await _apiInvoiceService.GetInvoiceAsync(entityId);
            return invoice?.Data?.EntityId ?? Guid.Empty;
        }
    }
}
