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
                var apiResponse = await ApiHttpClient.GetAsync(request.ToParameterQueryString("/timeoffs"));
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
                var apiResponse = await ApiHttpClient.GetAsync($"/timeoffs/{id}");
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
                var apiResponse = await ApiHttpClient.PostAsync($"/timeoffs", SerializeRequestPayload(payload));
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
                var apiResponse = await ApiHttpClient.PutAsync($"/timeoffs/{ id }", SerializeRequestPayload(payload));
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
                var apiResponse = await ApiHttpClient.PostAsync($"/timeoffs/cancel/{ id }", null);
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
                var apiResponse = await ApiHttpClient.DeleteAsync($"/timeoffs/{ id }");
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

                var approversResponse = await _administrationService.GetApprovalPathByModuleIdAsync(moduleResponse.Data.Id);
                if (!approversResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "approvers/modules", ModuleCode.Timeoff));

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

                var approverResponse = await _administrationService.GetApproverInfoAsync(moduleResponse.Data.Id);
                if (!approverResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var timesheetResponse = await ApiHttpClient.PostAsync($"/timeoffs/approval-queue", SerializeRequestPayload(approverResponse.Data));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "timeoffs/approval-queue"));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timesheetResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }
    }
}
