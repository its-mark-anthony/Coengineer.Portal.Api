using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiDepartmentService
        : ApiClientFactoryBase<DepartmentDto,
            DepartmentDto,
            DepartmentCreateDto,
            DepartmentUpdateDto,
            DepartmentsCriteria>,
        IApiDepartmentService
    {
        private readonly ILogger<ApiDepartmentService> _logger;

        public ApiDepartmentService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiDepartmentService> logger) :
                base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteDepartments)
        {
            _logger = logger;
        }
    }
}
