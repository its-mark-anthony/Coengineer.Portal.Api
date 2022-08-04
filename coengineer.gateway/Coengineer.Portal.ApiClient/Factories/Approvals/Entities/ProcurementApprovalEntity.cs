using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal class ProcurementApprovalEntity : IApprovalEntity
    {
        private readonly IApiProcurementService _procurementService;

        public ProcurementApprovalEntity(IApiProcurementService procurementService)
        {
            _procurementService = procurementService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new ProcurementsCriteriaDto() { Ids = new List<Guid>(entityIds) };
            var searchResults = await _procurementService.GetProcurementsAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var procurement = await _procurementService.GetProcurementAsync(entityId);

            if (procurement.Data != null &&
                !procurement.Data.LineItems.IsNullOrEmpty()) return true;

            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var procurement = await _procurementService.GetProcurementAsync(entityId);
            return procurement?.Data?.EntityId ?? Guid.Empty;
        }
    }
}
