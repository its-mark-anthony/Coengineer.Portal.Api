using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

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
            var entityRequest = new ProcurementsCriteria();
            entityRequest.EntityIds = entityIds;

            var searchResults = await _procurementService.GetProcurementsAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
        }
    }
}
