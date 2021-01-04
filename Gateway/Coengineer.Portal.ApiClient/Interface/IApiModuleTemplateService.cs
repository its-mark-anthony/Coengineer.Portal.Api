using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiModuleTemplateService
        : IApiClientFactoryBase<ModuleTemplateDto,
            ModuleTemplateDto,
            ModuleTemplateSaveDto,
            ModuleTemplateSaveDto,
            ModuleTemplatesCriteria>
    {
    }
}
