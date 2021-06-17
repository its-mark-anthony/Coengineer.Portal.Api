using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApproverService : ApiClientBase, IApiApproverService
    {
        public ApiApproverService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiApproverService> logger) :
          base(httpClient,
              httpClientOptions,
              apiConfig.AdministrationUrl,
              ApiConstants.ApiRouteApprovers,
              mapper,
              logger)
        {
        }

        public async Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/users/{ userId }";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ApproverDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApproverDto>(exception.Message);
            }
        }

        public async Task<Response<List<UserDto>>> GetAvailableUsersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/available-users";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<UserDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserDto>(exception.Message);
            }
        }

        public async Task<Response<List<ApproverDto>>> SearchApproversAsync(
            ApproversCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ApproversCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(apiEndPoint,
                    SerializeRequestPayload(apiCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ApproverDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApproverDto>(exception.Message);
            }
        }

        public async Task<Response<ApproverDto>> GetApproverAsync(
            Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApproverDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApproverDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApproverDto>(exception.Message);
            }
        }

        public async Task<Response<ApproverDto>> CreateApproverAsync(
            ApproverCreateDto payload)
        {
            return await CreateEntityAsync<ApproverDto, ApproverCreateDto>(payload);
        }

        public async Task<Response<ApproverDto>> UpdateApproverAsync(
            Guid id,
            ApproverUpdateDto payload)
        {
            return await UpdateEntityAsync<ApproverDto, ApproverUpdateDto>(id, payload);
        }

        public async Task<Response<ApproverDto>> DeleteApproverAsync(
            Guid id)
        {
            return await DeleteEntityAsync<ApproverDto>(id);
        }
    }
}
