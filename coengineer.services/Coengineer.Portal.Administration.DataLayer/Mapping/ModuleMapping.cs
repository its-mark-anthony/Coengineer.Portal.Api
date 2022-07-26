using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ModuleMapping
    {
        public static ModuleDto MapToModuleDto(Module module)
        {
            return module == null ? null : new ModuleDto
            {
                Id = module.Id,
                Code = module.Code,
                Name = module.Name,
                Description = module.Description
            };
        }

        public static List<ModuleDto> MapToModuleDtoList(IEnumerable<Module> modules)
        {
            if (modules.IsNullOrEmpty()) return null;

            return modules
                .Select(module => MapToModuleDto(module))
                .ToList();
        }
    }
}
