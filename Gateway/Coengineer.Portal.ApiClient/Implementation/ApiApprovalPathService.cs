using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApprovalPathService : ApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto>, IApiApprovalPathService
    {
        private readonly ILogger<ApiApprovalPathService> _logger;

        public ApiApprovalPathService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApprovalPathService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovalPaths)
        {
            _logger = logger;
        }
    }
}
