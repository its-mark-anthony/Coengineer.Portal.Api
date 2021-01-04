using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiModuleTemplateService
        : ApiClientFactoryBase<ModuleTemplateDto,
            ModuleTemplateDto,
            ModuleTemplateSaveDto,
            ModuleTemplateSaveDto,
            ModuleTemplatesCriteria>, IApiModuleTemplateService
    {
        public ApiModuleTemplateService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiModuleTemplateService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteModuleTemplates)
        { 
        }
    }
}
