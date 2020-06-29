using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IModuleService : IEntityService
    {
        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);

        Task<ServiceCollectionResponse<ModuleDto>> GetAllModulesAsync();
    }
}
