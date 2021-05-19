using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApprovalService : ApiClientBase, IApiApprovalService
    {
        private readonly ILogger<ApiApprovalService> _logger;

        public ApiApprovalService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApprovalService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovals)
        {
            _logger = logger;
        }

        public async Task<Response<ApprovalStatusDto>> SearchApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            try
            {
                var response = await ApiHttpClient()
                    .PostAsync($"/{ ApiRoute }/entity-status", SerializeRequestPayload(request));

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ApiRoute}/statistics"));
                }
                return await MapApiEntityResponseAsync<ApprovalStatusDto>(response.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalStatusDto>(exception.Message);
            }
        }
    }
}
