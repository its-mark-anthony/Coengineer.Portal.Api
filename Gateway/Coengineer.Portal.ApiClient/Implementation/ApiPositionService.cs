using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiPositionService
        : ApiClientFactoryBase<PositionDto,
            PositionDto,
            PositionCreateDto,
            PositionUpdateDto,
            PositionsCriteria>,
        IApiPositionService
    {
        private readonly ILogger<ApiPositionService> _logger;

        public ApiPositionService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiPositionService> logger) :
                base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRoutePositions)
        {
            _logger = logger;
        }
    }
}
