using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    internal interface IApprovalEntity
    {
        Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto;

        Task<bool> ValidateEntryAsync(Guid entityId);

        Task<Guid> GetEntityReferenceId(Guid entityId);
    }
}
