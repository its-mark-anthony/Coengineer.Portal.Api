using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientFactoryBase<
        ReportDto,
        ReportDetailsDto,
        ReportCreateDto,
        ReportUpdateDto>, IApiReportService
    {
        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReports)
        {
        }
    }
}
