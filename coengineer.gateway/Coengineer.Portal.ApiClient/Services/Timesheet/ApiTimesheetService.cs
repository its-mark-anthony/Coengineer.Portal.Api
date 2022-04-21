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
            TimesheetsCriteria criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                // Gets the corresponding entity ids from approval histories
                var approvalHistories = new List<ApprovalHistoryDto>();
                var userId = requester == ApiRequester.Secured ?
                        UserContext.UserId :
                        criteria.UserId;

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    UserIds = userId.HasValue ? new List<Guid>() { userId.Value } : null,
                    ModuleCode = EntityType.Timesheet,
                    EntityStatuses = criteria.Statuses,
                    LatestHistoryOnly = true
                };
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
                        return Response<List<TimesheetDto>>.Success(new List<TimesheetDto>());
                    }
                }

                // Get all the timesheets based from the obtained approval histories
                var entityIdList = new List<Guid>();
                if (!criteria.Ids.IsNullOrEmpty()) entityIdList.AddRange(criteria.Ids);
                entityIdList.AddRange(approvalHistories.Select(entity => entity.EntityId));
                criteria.Ids = entityIdList.AsEnumerable();
                criteria.TimeoffIds = await GetUserValidTimeoffIds(historyCriteria.UserIds);

                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ApiRoute}/search", SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));
                }
                var timesheetResponse = await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);

                // Gets the status of each record once the status to get history is not provided
                if (approvalHistories.IsNullOrEmpty() && criteria.Statuses.IsNullOrEmpty())
                {
                    historyCriteria.EntityIds = timesheetResponse.Data?.Select(entity => entity.Id);
                    var historyResponse = await _apiApprovalService.GetAllApprovalHistoriesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);
                }

                // Assign the corresponding status of each records
                timesheetResponse.Data?.ForEach(record =>
                {
                    var foundHistory = approvalHistories.Find(history => history.EntityId == record.Id);
                    if (foundHistory == null) { return; }
                    record.ApprovalStatus = foundHistory.EntityStatus;
                });
                return timesheetResponse;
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
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));
                }

                // Obtain and assign the associated approval status of the timesheet
                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDto>(apiTimesheetResponse.Content);
                await AttachApprovalProcessorToResponseAsync(timesheetResponse);
                await CheckApprovalPathAsync(timesheetResponse);
                return timesheetResponse;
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

                // Obtain and assign the associated approval status of the timesheet
                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);

                // TODO: Remove this temporarily
                //if (timesheetResponse.Data == null)
                //{
                //    // Send timesheet with determined week-range dates when not found
                //    var dateRange = NodatimeUtility.GetWeekRangeByDate(NodatimeUtility.ConvertStringToInstant(date));
                //    timesheetResponse.Data = new TimesheetDetailsDto()
                //    {
                //        DateFrom = dateRange.MinDate.Value,
                //        DateTo = dateRange.MaxDate.Value,
                //        UserId = UserContext.GetInstance().UserId
                //    };
                //}

                await AttachApprovalProcessorToResponseAsync(timesheetResponse);
                await CheckApprovalPathAsync(timesheetResponse);
                return timesheetResponse;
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
                ValidateTimesheetEntities(payload);

                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/save",
                    SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content);
                await CheckApprovalPathAsync(timesheetResponse);

                return timesheetResponse;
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

        public async Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(TimesheetsCriteria criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(
                    $"/{ApiRoute}/search-reports",
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveAllError,
                        $"{ ApiRoute }/search-reports"));
                }

                return await MapApiCollectionResponseAsync<TimesheetReportResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetReportResponseDto>(exception.Message);
            }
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
                await AttachApprovalProcessorToResponseAsync(timesheetResponse);
                await CheckApprovalPathAsync(timesheetResponse);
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

        private static void ValidateTimesheetEntities(TimesheetSaveDto payload)
        {
            if (payload.TimesheetDailies.IsNullOrEmpty()) { return; }

            // TODO: For improvement. Do not initialize here, or might be better the initialization of
            // entries should be done in microservice level.
            foreach (var timesheetDaily in payload.TimesheetDailies)
            {
                if (timesheetDaily.TimesheetEntries.IsNullOrEmpty())
                {
                    timesheetDaily.TimesheetEntries = new List<TimesheetSaveEntryDto>();
                    continue;
                }

                foreach (var timesheetEntry in timesheetDaily.TimesheetEntries)
                {
                    if (timesheetEntry.TimeIn == timesheetEntry.TimeOut)
                        throw new Exception(Resource.GetString(TimesheetResource.TimesheetEntryZeroDuration));
                }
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

        private async Task AttachApprovalProcessorToResponseAsync(Response<TimesheetDto> response)
        {
            if (response?.Data == null) { return; }
            var approvalRequest = new ApprovalStatusRequestDto()
            {
                EntityId = response.Data.Id,
                EntityType = EntityType.Timesheet
            };
            var approvalStatus = await _apiApprovalService.GetAllApprovalStatusAsync(approvalRequest);
            response.Data.ApprovalStatus = approvalStatus.Data?.Status ?? ApprovalStatus.None;
            response.Data.ApprovalProcessor = approvalStatus.Data?.ApprovalProcessor;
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

        // For Improvement, Try to validate Approval Path of User's Timesheet on Microservice level.
        private async Task CheckApprovalPathAsync(Response<TimesheetDto> response)
        {
            try
            {
                if (response.Data != null)
                {
                    await _apiApprovalService.ValidateUserApprovalPath(response.Data.UserId, EntityType.Timesheet);
                    response.Data.HasApprovalPath = true;
                }
            }
            catch (Exception exception)
            {
            }
        }
    }
}
