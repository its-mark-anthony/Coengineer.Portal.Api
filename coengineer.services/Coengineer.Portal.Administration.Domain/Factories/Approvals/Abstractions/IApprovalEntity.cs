using Coengineer.Portal.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    internal interface IApprovalEntity
    {
        Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto;

        Task<bool> ValidateEntryAsync(Guid entityId);

        Task<Guid> GetEntityReferenceId(Guid entityId);

        Task<EntityThresholdDto> CheckEntityAutoApproveAsync(Guid entityId);
    }
}
