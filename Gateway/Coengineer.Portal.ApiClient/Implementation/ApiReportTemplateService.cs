using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportTemplateService
        : ApiClientFactoryBase<ReportTemplateDto,
            ReportTemplateDto,
            ReportTemplateSaveDto,
            ReportTemplateSaveDto>, IApiReportTemplateService
    {
        public ApiReportTemplateService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportTemplateService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReportTemplates)
        { 
        }
    }
}
