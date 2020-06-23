using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IModuleService : IEntityService
    {
        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(int code);

        Task<ServiceCollectionResponse<ModuleDto>> GetAllModulesAsync();
    }
}
