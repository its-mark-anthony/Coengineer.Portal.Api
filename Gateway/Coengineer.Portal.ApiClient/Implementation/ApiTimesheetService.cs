using System;
using System.Collections.Generic;
using System.Linq;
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
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly ILogger<ApiTimesheetService> _logger;
        private readonly IApiProjectService _projectService;
        private readonly IApiAdministrationService _administrationService;

        public ApiTimesheetService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiTimesheetService> logger,
            IApiProjectService projectService,
            IApiAdministrationService administrationService) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl)
        {
            _logger = logger;
            _projectService = projectService;
            _administrationService = administrationService;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
        {
            try
            {
                var apiTimesheetResponse = await ApiHttpClient.GetAsync($"/timesheets/{id}");
                if (!apiTimesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiTimesheetResponse.Content);

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDate(string date)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/timesheets/week-range/{date}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync(request.ToParameterQueryString("/timesheets"));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            try
            {
                ValidateProperties(payload);
                var apiResponse = await ApiHttpClient.PostAsync($"/timesheets/save", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError, "timesheets"));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
            }
            catch (UnprocessableEntityException exception)
            {
                _logger.LogError(exception.ErrorMessage);
                return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(exception.ErrorMessage);
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timesheets/{ id }/submit", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SubmitEntityError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(Guid id, string comment)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timesheets/{ id }/reopen?comment={ comment }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ReopenEntityError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        private async Task<ServiceEntityResponse<TimesheetDetailsDto>> MapTaskToTimesheetDailiesAsync(ServiceEntityResponse<TimesheetDetailsDto> timesheetResponse)
        {
            var tasksIds = (timesheetResponse.Data != null && timesheetResponse.Data.TimesheetDailies != null) ?
                            timesheetResponse.Data.TimesheetDailies.Select(daily => daily.TimesheetEntries.Select(entry => entry.TaskId))
                            .SelectMany(a => a)
                            .Distinct() : new List<Guid>();
            if (tasksIds.Count() == 0)
                return timesheetResponse;

            var taskResponse = await _projectService.GetTasksByIdsAsync(new IdListDto() { IdList = tasksIds });
            timesheetResponse.Data.TimesheetDailies = timesheetResponse.Data.TimesheetDailies.Select(daily =>
            {
                daily.TimesheetEntries = daily.TimesheetEntries.Select(entry =>
                {
                    entry.Task = taskResponse.Data.FirstOrDefault(task => task.Id == entry.TaskId);
                    return entry;
                });

                return daily;
            });

            return timesheetResponse;
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetTimesheetApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timesheet));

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

        public async Task<ServiceCollectionResponse<TimesheetDetailsDto>> GetTimesheetApprovalQueueAsync()
        {
            try
            {
                var moduleResponse = await _administrationService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timesheet));

                var approverResponse = await _administrationService.GetApproverInfoAsync(moduleResponse.Data.Id);
                if (!approverResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var timesheetResponse = await ApiHttpClient.PostAsync($"/timesheets/approval-queue", SerializeRequestPayload(approverResponse.Data));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "timesheets/approval-queue"));

                return await MapApiCollectionResponseAsync<TimesheetDetailsDto>(timesheetResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDetailsDto>(exception.Message);
            }
        }
    }
}
