using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTimeoffService : ApiClientBase, IApiTimeoffService
    {
        private readonly ILogger<ApiTimeoffService> _logger;
        private readonly IApiModuleService _apiModuleService;
        private readonly IApiApproverService _apiApproverService;

        public ApiTimeoffService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IApiModuleService apiModuleService,
            IApiApproverService apiApproverService,
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, apiConfig.TimeoffUrl)
        {
            _logger = logger;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString("/timeoffs"));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));
                }
                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/timeoffs/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/timeoffs", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, "timeoffs"));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PutAsync($"/timeoffs/{ id }", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/timeoffs/cancel/{ id }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "timeoffs/cancel", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().DeleteAsync($"/timeoffs/{ id }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetTimeoffApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var userId = UserContext.GetInstance().UserId;
                var approversResponse = await _apiApproverService.GetApprovalPathAsync(userId, moduleResponse.Data.Id);
                if (!approversResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError,
                        $"approvers/user={ userId }&moduleId={ moduleResponse.Data.Id }"));

                return approversResponse;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueSummaryAsync(DbRequest request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApproverService.GetApproverPathSummary(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var timeoffResponse = await ApiHttpClient()
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue-summary"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync(DbRequest request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApproverService.GetApproverPathSummary(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var timeoffResponse = await ApiHttpClient()
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
                foreach (var timeoff in timeoffs.Data)
                {
                    timeoff.PendingApprover = approvalPathSummaryResponse.Data
                        .FirstOrDefault(a => a.UserIds.Contains(timeoff.UserId)).ApprovalOrderNumber == timeoff.ApprovalSequenceNumber ?
                            PendingApproverType.Mine : PendingApproverType.Unknown;
                }

                return timeoffs;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient().GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _apiApproverService.GetApprovalPathAsync(timeoff.Data.UserId, moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                    throw new Exception(Resource.GetString(CoreResource.UnauthorizedAccessError));

                var statusUpdateDetailed = new TimeoffApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    IsFinalApprover = !approvalPathResponse.Data.ApprovalPathItems
                        .Any(pathItem => pathItem.ApprovalOrderNumber == approvalPathItem.ApprovalOrderNumber + 1),
                    StatusUpdate = approveInfo
                };

                var timeoffResponse = await ApiHttpClient().PostAsync($"/timeoffs/{ id }/approve",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient().GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _apiApproverService.GetApprovalPathAsync(timeoff.Data.UserId, moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                    throw new Exception(Resource.GetString(CoreResource.UnauthorizedAccessError));

                var statusUpdateDetailed = new TimeoffRejectDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    StatusUpdate = rejectInfo
                };

                var timeoffResponse = await ApiHttpClient().PostAsync($"/timeoffs/{ id }/reject",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RejectEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRange(Guid userId, string dateFrom, string dateTo)
        {
            var timeoffResponse = await ApiHttpClient().GetAsync($"/timeoffs/duration?userId={userId}&dateFrom={dateFrom}&dateTo={dateTo}");
            if (!timeoffResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));

            return await MapApiEntityResponseAsync<decimal>(timeoffResponse.Content);
        }
    }
}
