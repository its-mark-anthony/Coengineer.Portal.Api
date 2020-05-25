using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly ILogger<ApiTimesheetService> _logger;

        public ApiTimesheetService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiTimesheetService> logger) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/timesheets/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto dto)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timesheets/save", MapHttpContent(dto));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError, "timesheets"));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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
    }
}
