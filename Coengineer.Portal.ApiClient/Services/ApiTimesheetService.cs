using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly ILogger<ApiTimesheetService> _logger;

        public ApiTimesheetService(
            HttpClient httpClient,
            IApiClientConfig apiConfig,
            ILogger<ApiTimesheetService> logger) :
          base(httpClient, apiConfig.TimesheetUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/timesheets/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception($"Unable to retrieve record from /timesheets/{id} microservice");

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByRangeAsync(string dateFrom, string dateTo)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/timesheets/range?dateFrom={ dateFrom }&dateTo={ dateTo }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception($"Unable to retrieve record from /timesheets/dateFrom={ dateFrom }&dateTo={ dateTo } microservice");

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync("/timesheets");
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception($"Unable to retrieve all record from /timesheets microservice");
                }
                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> SearchTimesheetsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timesheets/search", MapHttpContent(request));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception($"Unable to retrieve timesheet record from /timesheets microservice");

                var searchRecord = await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
                

                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }
    }
}
