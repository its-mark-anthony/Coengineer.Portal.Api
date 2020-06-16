using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiAdministrationService : ApiClientBase, IApiAdministrationService
    {
        private readonly ILogger<ApiAdministrationService> _logger;

        public ApiAdministrationService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiAdministrationService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync("/identity");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserIdentityDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByTokenAsync(string token)
        {
            try
            {
                ApiHttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(ApiConstants.HttpSchemeBearer, token);
                var apiResponse = await ApiHttpClient.GetAsync("/identity");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserIdentityDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserDto>> GetUserByIdAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/users/{ id }");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/modules/{ (int)code }");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ModuleDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ModuleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ModuleDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid userId, Guid moduleId)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/approval-paths/users/{ userId }/modules/{ moduleId }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, $"/approval-paths/users/{ userId }/modules/{ moduleId }"));

                return await MapApiEntityResponseAsync<ApprovalPathDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathSummaryDto>> GetApproverPathSummary(Guid moduleId)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/approvers/path-summary/{ moduleId }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, $"/approvers/path-summary/{ moduleId }"));

                return await MapApiEntityResponseAsync<ApprovalPathSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathSummaryDto>(exception.Message);
            }
        }

    }
}
