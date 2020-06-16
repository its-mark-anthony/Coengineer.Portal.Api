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
        private readonly IApiAdministrationService _administrationService;

        public ApiTimeoffService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IApiAdministrationService administrationService,
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, apiConfig.TimeoffUrl)
        {
            _logger = logger;
            _administrationService = administrationService;
        }

        public async Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString("/timeoffs"));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));
                }
                return await MapApiCollectionResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDto>(exception.Message);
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
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var userId = UserContext.GetInstance().UserId;
                var approversResponse = await _administrationService.GetApprovalPathAsync(userId, moduleResponse.Data.Id);
                if (!approversResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, $"approvers/user={ userId }&moduleId={ moduleResponse.Data.Id }"));

                return approversResponse;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync()
        {
            try
            {
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approverPathSummaryResponse = await _administrationService.GetApproverPathSummary(moduleResponse.Data.Id);
                if (!approverPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var timeoffResponse = await ApiHttpClient().PostAsync($"/timeoffs/approval-queue", SerializeRequestPayload(approverPathSummaryResponse.Data));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "timeoffs/approval-queue"));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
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
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient().GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _administrationService.GetApprovalPathAsync(timeoff.Data.UserId, moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems.FirstOrDefault(a => a.Approver.UserId == currentUserId);

                var statusUpdateDetailed = new TimeoffApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    IsFinalApprover = !approvalPathResponse.Data.ApprovalPathItems.Any(a => a.ApprovalOrderNumber == approvalPathItem.ApprovalOrderNumber + 1),
                    StatusUpdate = approveInfo
                };

                var timeoffResponse = await ApiHttpClient().PostAsync($"/timeoffs/{ id }/approve", SerializeRequestPayload(statusUpdateDetailed));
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
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient().GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _administrationService.GetApprovalPathAsync(timeoff.Data.UserId, moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems.FirstOrDefault(a => a.Approver.UserId == currentUserId);

                var statusUpdateDetailed = new TimeoffRejectDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    StatusUpdate = rejectInfo
                };

                var timeoffResponse = await ApiHttpClient().PostAsync($"/timeoffs/{ id }/reject", SerializeRequestPayload(statusUpdateDetailed));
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
    }
}
