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
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiTimeoffService> logger,
            IApiApprovalService apiApprovalService) :
          base(httpClient, 
              httpClientOptions, 
              apiConfig.TimesheetUrl, 
              ApiConstants.ApiRouteTimeOffs,
              mapper,
              logger)
        {
            _apiApprovalService = apiApprovalService;
        }

        public async Task<Response<List<TimeoffDto>>> SearchTimeoffsAsync(
            TimeoffsCriteria criteria,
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
                var timeoffRangeResponse = await MapApiEntityResponseAsync<TimeoffRangeDto>(response.Content);

                // Obtain and assign the associated approval status of the timeoff
                if (timeoffRangeResponse.Data != null)
                {
                    var approvalRequest = new ApprovalStatusRequestDto()
                    {
                        EntityId = timeoffRangeResponse.Data.Id,
                        EntityType = ModuleCode.Timeoff
                    };
                    var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
                    timeoffRangeResponse.Data.Status = approvalStatus.Data?.Status ?? ApprovalStatus.None;
                    timeoffRangeResponse.Data.ApprovalProcessor = approvalStatus.Data?.ApprovalProcessor;
                }
                return timeoffRangeResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffRangeDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffRangeDto>>> SearchTimeoffRangesAsync(
            TimeoffRangesCriteria criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var userId = requester == ApiRequester.Secured ?
                                        UserContext.GetInstance().UserId :
                                        criteria.UserId;
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    UserIds = userId.HasValue ? new List<Guid>() { userId.Value } : null,
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatuses = criteria.Statuses,
                    LatestHistoryOnly = true
                };
                var approvalHistories = new List<ApprovalHistoryDto>();
                if (!criteria.Statuses.IsNullOrEmpty())
                {
                    var historyResponse = await _apiApprovalService.GetAllApprovalHistoriesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);

                    if (approvalHistories.IsNullOrEmpty())
                    {
                        return Response<List<TimeoffRangeDto>>.Success(new List<TimeoffRangeDto>());
                    }
                }

                var entityIdList = new List<Guid>();
                if (!criteria.Ids.IsNullOrEmpty()) entityIdList.AddRange(criteria.Ids);
                entityIdList.AddRange(approvalHistories.Select(entity => entity.EntityId));
                criteria.Ids = entityIdList.AsEnumerable();

                // Search for reports informations in timeoffs microservice
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync($"/{ApiRoute}/range/search", SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/range/search"));

                var timeoffRangeResponse = await MapApiCollectionResponseAsync<TimeoffRangeDto>(apiResponse.Content);
                if (approvalHistories.IsNullOrEmpty() && criteria.Statuses.IsNullOrEmpty())
                {
                    historyCriteria.EntityIds = timeoffRangeResponse.Data?.Select(entity => entity.Id);
                    var historyResponse = await _apiApprovalService.GetAllApprovalHistoriesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);
                }

                // Assign the corresponding status of each records
                timeoffRangeResponse.Data.ForEach(record =>
                {
                    var foundHistory = approvalHistories.Find(history => history.EntityId == record.Id);
                    if (foundHistory == null) { return; }
                    record.Status = foundHistory.EntityStatus;
                });

                return timeoffRangeResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffRangeDto>>(exception.Message);
            }
        }

        public async Task<Response<TimeoffRangeDto>> UpdateTimeoffRangeAsync(Guid id, TimeoffRangeUpdateDto payload)
        {
            try
            {
                var timeoffResponse = await GetTimeoffRangeAsync(id);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                if (timeoffResponse.Data.Status != ApprovalStatus.WaitingForApproval &&
                    timeoffResponse.Data.Status != ApprovalStatus.Rejected)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffRangeDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoffResponse.Data.Status));
                }

                var updateResponse = await ApiHttpClient(ApiRequester.Admin).PutAsync(
                    $"/{ApiRoute}/range/{id}", SerializeRequestPayload(payload));

                return updateResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<TimeoffRangeDto>(updateResponse.Content) :
                    MapApiErrorEntityResponse<TimeoffRangeDto>(updateResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffRangeDto>(exception.Message);
            }
        }

        public async Task<Response<TimeoffRangeDto>> CreateTimeoffRangeAsync(TimeoffRangeCreateDto payload)
        {
            try
            {
                await _apiApprovalService.ValidateUserApprovalPath(UserContext.GetInstance().UserId, ModuleCode.Timeoff);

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
    }
}
