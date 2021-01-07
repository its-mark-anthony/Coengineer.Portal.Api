using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IModuleService
        : IEntityServiceBase<AdministrationDbContext,
            Module,
            ModuleDto,
            ModuleDto,
            ModuleCreateDto,
            ModuleUpdateDto,
            ModulesCriteria>
    {
        Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);
    }
}
