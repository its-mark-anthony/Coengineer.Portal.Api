using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiModuleService : IApiClientFactoryBase<ModuleDto,
        ModuleDto,
        ModuleCreateDto,
        ModuleUpdateDto,
        ModulesCriteria>
    {
        Task<Response<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);
    }
}
