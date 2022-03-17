using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTaskHoursService : ApiClientBase, IApiTaskHoursService
    {
        public ApiTaskHoursService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteTimesheets,
                httpClient,
                serviceProvider)
        {
        }

        public async Task<Response<List<TaskActualHoursDto>>> GetTaskActualHoursAsync(
            TimesheetEntriesCriteria criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ ApiRoute }/task-durations", SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/task-durations"));

                return await MapApiCollectionResponseAsync<TaskActualHoursDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TaskActualHoursDto>(exception.Message);
            }
        }
    }
}
