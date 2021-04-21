using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IModuleService : IEntityServiceBase
    {
        Task<Response<List<ModuleDto>>> GetEntitiesAsync(
            Request<ModulesCriteria> request);

        Task<Response<ModuleDto>> GetModuleByCodeAsync(ModuleCode code);
    }
}
