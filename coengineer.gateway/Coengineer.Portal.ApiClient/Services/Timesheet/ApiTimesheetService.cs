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
        private readonly IApiApprovalService _apiApprovalService;

        public ApiTimesheetService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiApprovalService apiApprovalService)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteTimesheets,
                httpClient,
                serviceProvider)
        {
            _apiApprovalService = apiApprovalService;
        }

        public async Task<Response<List<TimesheetDto>>> GetUserTimesheetsAsync(TimesheetsCriteriaDto criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/{ApiRoute}{ criteria.ToQueryParameter() }");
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

        public async Task<Response<List<TimesheetOverdueDto>>> GetAllTimesheetOverdueAsync(
            TimesheetOverduesCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                criteria.UserId = (requester == ApiRequester.Secured) ?
                        UserContext.UserId :
                        criteria.UserId;

                var apiResponse = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/overdue{ criteria.ToQueryParameter() }");
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));
                }
                return await MapApiCollectionResponseAsync<TimesheetOverdueDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetOverdueDto>(exception.Message);
            }
        }

        public async Task<IEnumerable<Guid>> GetUserValidTimeoffIds(IEnumerable<Guid> userIds)
        {
            // Obtain the timeoff statuses
            var offHistoryRequest = new ApprovalHistoriesCriteria()
            {
                TargetEntityType = EntityType.Timeoff,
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

                return await MapApiEntityResponseAsync<TimesheetDto>(apiResponse.Content); ;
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

        public async Task<Response<WeekRangeDateDto>> GetWeekDateCoverage(string date)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{date}/coverage";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<WeekRangeDateDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<WeekRangeDateDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimesheetDto>>> GetGenerateReportTimesheetAsync(ReportGenerateTimesheetCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/report{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }
    }
}
