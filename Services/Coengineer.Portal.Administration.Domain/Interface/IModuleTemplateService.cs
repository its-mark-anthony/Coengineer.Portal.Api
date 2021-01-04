using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IModuleTemplateService
        : IEntityServiceBase<AdministrationDbContext,
            ModuleTemplate,
            ModuleTemplateDto,
            ModuleTemplateDto,
            ModuleTemplateSaveDto,
            ModuleTemplateSaveDto,
            ModuleTemplatesCriteria>
    {
    }
}
