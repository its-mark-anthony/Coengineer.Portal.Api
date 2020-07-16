using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiModuleService
        : IApiClientFactoryBase<ModuleDto,
            ModuleDto,
            ModuleCreateDto,
            ModuleUpdateDto>
    {
        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);
    }
}
