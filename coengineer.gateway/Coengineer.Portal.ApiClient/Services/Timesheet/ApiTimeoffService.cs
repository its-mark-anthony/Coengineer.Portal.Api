using System;
using System.Collections.Generic;
using System.Linq;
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
    public class ApiTimeoffService : ApiClientBase, IApiTimeoffService
    {
        private readonly IApiApprovalService _apiApprovalService;

        public ApiTimeoffService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiApprovalService apiApprovalService)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteTimeOffs,
                httpClient,
                serviceProvider)
        {
            _apiApprovalService = apiApprovalService;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(
            TimeoffsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ ApiRoute }/search",
                        SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<TimeoffDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<TimeoffDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffDto>>(exception.Message);
            }
        }

        public async Task<Response<TimeoffRangeDto>> GetTimeoffRangeAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                // Obtain the entity information
                var response = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/range/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, $"{ApiRoute}/range", id));
                }
                return await MapApiEntityResponseAsync<TimeoffRangeDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffRangeDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                criteria.UserId = requester == ApiRequester.Secured ?
                                        UserContext.UserId :
                                        criteria.UserId;

                // Search for reports informations in timeoffs microservice
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync($"/{ApiRoute}/range/search", SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/range/search"));

                return await MapApiCollectionResponseAsync<TimeoffRangeDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffRangeDto>>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> GetTimeoffWeekByDateAsync(
            string date,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiResponse = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/week-range/{date}");

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<TimeoffRangeDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<TimeoffRangeDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffRangeDto>>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> GetUserTimeoffWeekByDateAsync(
            string date,
            Guid userId,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiResponse = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/week-range/{date}/users/{userId}");

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<TimeoffRangeDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<TimeoffRangeDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffRangeDto>>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateTimeoffRangeAsync(
            Guid id,
            TimeoffRangeSaveDto payload)
        {
            try
            {
                var updateResponse = await ApiHttpClient(ApiRequester.Admin).PutAsync(
                    $"/{ApiRoute}/range/{id}", SerializeRequestPayload(payload));

                return updateResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<IdResponseDto>(updateResponse.Content) :
                    MapApiErrorEntityResponse<IdResponseDto>(updateResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeSaveDto payload)
        {
            try
            {
                await _apiApprovalService.ValidateUserApprovalPath(
                    UserContext.UserId,
                    EntityType.Timeoff);

                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/range", SerializeRequestPayload(payload));

                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError));

                return await MapApiEntityResponseAsync<TimeoffRangeDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffRangeDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffStatusDto>>> GetTimeoffStatusMonthAsync(
           TimeoffStatusCriteriaDto criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync($"/{ApiRoute}/status/month{criteria.ToQueryParameter()}");

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<TimeoffStatusDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<TimeoffStatusDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffStatusDto>>(exception.Message);
            }
        }
    }
}
