using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IModuleService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<ModuleDto>> GetEntitiesAsync(
            DbRequest<ModulesCriteria> request);

        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);
    }
}
