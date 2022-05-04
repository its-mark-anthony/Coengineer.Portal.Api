using System;
using System.Collections.Generic;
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
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly IApiCompanyService _apiCompanyService;
        private readonly IApiApprovalService _apiApprovalService;
        private readonly IApiTimeoffService _apiTimeoffService;

        public ApiTimesheetService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiCompanyService apiCompanyService,
            IApiApprovalService apiApprovalService,
            IApiTimeoffService apiTimeoffService)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteTimesheets,
                httpClient,
                serviceProvider)
        {
            _apiCompanyService = apiCompanyService;
            _apiApprovalService = apiApprovalService;
            _apiTimeoffService = apiTimeoffService;
        }

        public async Task<Response<List<TimesheetDto>>> GetAllTimesheetsAsync(
            TimesheetsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                criteria.UserId = requester == ApiRequester.Secured ? UserContext.UserId : criteria.UserId;

                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ApiRoute}/search",
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDto>> GetTimesheetAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                // Obtain the entity information, including those with manage permission to get other people timesheet
                var apiTimesheetResponse = await ApiHttpClient(requester).GetAsync($"/timesheets/{id}");
                if (!apiTimesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDto>(apiTimesheetResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDto>> GetTimesheetByDateAsync(string date)
        {
            try
            {
                // Obtain the entity information
                var apiResponse = await ApiHttpClient().GetAsync($"/timesheets/week-range/{date}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                return await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDto>> SaveTimesheetAsync(
            TimesheetSaveDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/save",
                    SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError));

                return await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null
                    ? exception.Message : exception.InnerException.Message;
                Logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDto>(errorMessage);
            }
        }

        public async Task<Response<List<TimesheetDto>>> GetAllTimesheetOverdueAsync(
            TimesheetOverduesCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiCriteria = Mapper.Map<TimesheetOverduesCriteria>(criteria);

                apiCriteria.UserId = (requester == ApiRequester.Secured) ?
                        UserContext.UserId :
                        criteria.UserId;

                apiCriteria.TimeoffIds = await GetUserValidTimeoffIds(new List<Guid>() { apiCriteria.UserId.Value });

                var companySettings = await _apiCompanyService.GetSettingsAsync();
                if (companySettings.Succeeded)
                {
                    var overdueDurationStr = companySettings.Data
                        .SelectMany(category => category.Settings)
                        .FirstOrDefault(setting => setting.Code == SettingConstants.CompanyTimesheetOverdueDuration)
                        ?.Value;
                    if (overdueDurationStr != null && int.TryParse(overdueDurationStr, out var ovedueDuration))
                        apiCriteria.OverdueOffset = ovedueDuration;
                }

                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ApiRoute}/overdue", SerializeRequestPayload(apiCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));
                }
                var timesheetResponse = await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    UserIds = new List<Guid>() { apiCriteria.UserId.Value },
                    ModuleCode = EntityType.Timesheet,
                    LatestHistoryOnly = true
                };
                historyCriteria.EntityIds = timesheetResponse.Data?.Select(entity => entity.Id);

                var historyResponse = await _apiApprovalService.GetAllApprovalHistoriesAsync(historyCriteria);
                if (!historyResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                }
                var approvalHistories = new List<ApprovalHistoryDto>();
                approvalHistories.AddRange(historyResponse.Data);

                // Assign the corresponding status of each records
                timesheetResponse.Data.ForEach(record =>
                {
                    var foundHistory = approvalHistories.Find(history => history.EntityId == record.Id);
                    if (foundHistory == null) { return; }
                    record.ApprovalStatus = foundHistory.EntityStatus;
                });

                // Get Pending Approval Paths
                timesheetResponse.Data = timesheetResponse.Data
                    .Where(timesheet => CommonUtility.GetUnsubmittedStatuses().Contains(timesheet.ApprovalStatus)).ToList();

                // Search overdue timeoffs
                timesheetResponse.Data = await SearchOverdueTimeoffWeek(apiCriteria.UserId.Value, timesheetResponse.Data);
                timesheetResponse.TotalCount = timesheetResponse.Data.Count;

                return timesheetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<IEnumerable<Guid>> GetUserValidTimeoffIds(IEnumerable<Guid> userIds)
        {
            // Obtain the timeoff statuses
            var offHistoryRequest = new ApprovalHistoriesCriteria()
            {
                ModuleCode = EntityType.Timeoff,
                EntityStatuses = new[] { ApprovalStatus.Approved, ApprovalStatus.WaitingForApproval },
                UserIds = userIds
            };
            var offHistoryResponse = await _apiApprovalService.GetAllApprovalHistoriesAsync(offHistoryRequest);
            if (!offHistoryResponse.Succeeded)
                return null;

            // Request the actual overdue on microservice
            return offHistoryResponse.Data.Select(history => history.EntityId).Distinct();
        }

        public async Task<Response<TimesheetDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date)
        {
            try
            {
                // Obtain the entity from microservice
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/timesheets/week-range/{date}/users/{userId}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                // Attach the corresponding approval status of the entity
                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);
                return timesheetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDto>> CloneTimesheetAsync(
            Guid id,
            string dateString)
        {
            try
            {
                var apiResponse = await ApiHttpClient()
                    .PostAsync($"/{ ApiRoute }/clone/{ id }/week-range/{ dateString }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, id));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);
                return timesheetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimesheetStatusDto>>> GetTimesheetStatusMonthAsync(
            TimesheetStatusCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/status/month{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<TimesheetStatusDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimesheetStatusDto>>(exception.Message);
            }
        }

        private async Task<List<TimesheetDto>> SearchOverdueTimeoffWeek(Guid userId, List<TimesheetDto> timesheetData)
        {
            // check timeoff week (without daily entries)
            var haveTimeoffWeekOnly = timesheetData
                    .Where(record =>
                        record.TimesheetDailies.IsNullOrEmpty() &&
                        !record.Timeoffs.IsNullOrEmpty())
                    .Any();
            if (!haveTimeoffWeekOnly)
                return timesheetData;

            //Check Timeoff Week
            var timesheetFilteredData = new List<TimesheetDto>();
            foreach (var record in timesheetData)
            {
                if (record.TimesheetDailies.IsNullOrEmpty() && !record.Timeoffs.IsNullOrEmpty())
                {
                    var timeOffCriteria = new TimeoffRangesCriteria()
                    {
                        UserId = userId,
                        StartDate = record.DateFrom,
                        EndDate = record.DateTo
                    };

                    // Consider overdue timeoffs without approval
                    var timeoffRangeResponse = await _apiTimeoffService.SearchTimeoffRangesAsync(timeOffCriteria);
                    if (!timeoffRangeResponse.Data.IsNullOrEmpty() &&
                        timeoffRangeResponse.Data
                        .Where(timeoff =>
                            CommonUtility.GetUnsubmittedStatuses(EntityType.Timeoff).Contains(timeoff.ApprovalStatus))
                        .Any())
                        timesheetFilteredData.Add(record);
                }
                else
                    timesheetFilteredData.Add(record);
            }
            timesheetData = timesheetFilteredData;

            return timesheetData;
        }
    }
}
