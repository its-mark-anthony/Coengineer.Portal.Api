using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiCompanyService
        : ApiClientFactoryBase<CompanyDto,
            CompanyDetailsDto,
            CompanyCreateDto,
            CompanyUpdateDto>,
        IApiCompanyService
    {
        private readonly ILogger<ApiCompanyService> _logger;

        public ApiCompanyService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiCompanyService> logger) :
                base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteCompanies)
        {
            _logger = logger;
        }
    }
}
