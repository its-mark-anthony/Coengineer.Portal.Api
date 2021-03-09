using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProjectManagerService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<ProjectManagerDto>> GetEntitiesAsync(
            DbRequest<ProjectManagersCriteria> request);

        Task<ServiceEntityResponse<ProjectManagerDetailsDto>> GetEntityAsync(Guid id);
    }
}
