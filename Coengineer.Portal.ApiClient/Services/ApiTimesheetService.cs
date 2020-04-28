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

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetRecordsAsync()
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
    }
}
