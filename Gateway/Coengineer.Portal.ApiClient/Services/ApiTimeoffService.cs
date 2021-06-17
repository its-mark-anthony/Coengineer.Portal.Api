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
                // Gets the corresponding entity ids from approval histories
                var approvalHistories = new List<ApprovalHistoryDto>();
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
                if (!criteria.Statuses.IsNullOrEmpty())
                {
                    var historyResponse = await _apiApprovalService.SearchApprovalHistoriesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);
                }

                // Get all the timeoffs based from the obtained approval histories
                var entityIdList = new List<Guid>();
                if (!criteria.Ids.IsNullOrEmpty()) entityIdList.AddRange(criteria.Ids);
                entityIdList.AddRange(approvalHistories.Select(entity => entity.EntityId));
                criteria.Ids = entityIdList.AsEnumerable();

                var serviceCriteria = Mapper.Map<TimeoffsCriteria>(criteria);
                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ApiRoute}/search", SerializeRequestPayload(serviceCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));
                }
                var timeoffResponse = await MapApiCollectionResponseAsync<TimeoffDto>(apiResponse.Content);

                // Gets the status of each record once the status to get history is not provided
                if (approvalHistories.IsNullOrEmpty() && criteria.Statuses.IsNullOrEmpty())
                {
                    historyCriteria.EntityIds = timeoffResponse.Data?.Select(entity => entity.Id);
                    var historyResponse = await _apiApprovalService.SearchApprovalHistoriesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);
                }

                // Assign the corresponding status of each records
                timeoffResponse.Data.ForEach(record =>
                {
                    var foundHistory = approvalHistories.Find(history => history.EntityId == record.Id);
                    if (foundHistory == null) { return; }
                    record.Status = foundHistory.EntityStatus;
                });
                return timeoffResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria)
        {
            try
            {
                // Obtain approval histories data information
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatuses = new[] { ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalService.SearchApprovalHistoriesAsync(historyCriteria);
                if (!getHistoryResponse.Succeeded)
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));

                // Search for reports informations in timeoffs microservice
                criteria.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct();
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/search-reports", SerializeRequestPayload(criteria));

                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/search-reports"));

                return await MapApiCollectionResponseAsync<TimeoffReportResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffReportResponseDto>(exception.Message);
            }
        }

        public async Task<Response<TimeoffDto>> GetTimeoffAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                // Obtain the entity information
                var response = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));
                }
                var timeoffResponse = await MapApiEntityResponseAsync<TimeoffDto>(response.Content);

                // Obtain and assign the associated approval status of the timeoff
                if (timeoffResponse.Data != null)
                {
                    var approvalRequest = new ApprovalStatusRequestDto()
                    {
                        EntityId = id,
                        EntityType = ModuleCode.Timeoff
                    };
                    var approvalStatus = await _apiApprovalService.SearchApprovalStatusAsync(approvalRequest);
                    timeoffResponse.Data.Status = approvalStatus.Data?.Status ?? ApprovalStatus.None;
                    timeoffResponse.Data.ApprovalProcessor = approvalStatus.Data?.ApprovalProcessor;
                }
                return timeoffResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<Response<TimeoffRangeDto>> CreateTimeoffAsync(TimeoffCreateDto payload)
        {
            try
            {
                // Obtain History information of the time
                var userId = UserContext.GetInstance().UserId;
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    UserIds = new List<Guid>() { UserContext.GetInstance().UserId },
                    EntityStatuses = new[] { ApprovalStatus.Drafted, ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalService.SearchApprovalHistoriesAsync(historyCriteria);
                if (!getHistoryResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));
                }

                // Creates the timeoff based on range provided
                var createPayload = Mapper.Map<TimeoffCreateDetailsDto>(payload);
                createPayload.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct();

                var apiResponse = await ApiHttpClient().PostAsync($"/{ApiRoute}", SerializeRequestPayload(createPayload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError));
                }

                var timeoffsResponse = await MapApiEntityResponseAsync<TimeoffRangeDto>(apiResponse.Content);
                return timeoffsResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffRangeDto>(exception.Message);
            }
        }

        public async Task<Response<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto payload)
        {
            try
            {
                var timeoffResponse = await GetTimeoffAsync(id);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                // Validate the timeoff first if they can still update, otherwise throw error.
                var timeoff = timeoffResponse.Data;
                if (timeoff.Status != ApprovalStatus.WaitingForApproval && 
                    timeoff.Status != ApprovalStatus.Rejected)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var updateResponse = await ApiHttpClient(ApiRequester.Admin).PutAsync(
                    $"/{ApiRoute}/{id}", SerializeRequestPayload(payload));

                return updateResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<TimeoffDto>(updateResponse.Content) :
                    MapApiErrorEntityResponse<TimeoffDto>(updateResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }
    }
}
