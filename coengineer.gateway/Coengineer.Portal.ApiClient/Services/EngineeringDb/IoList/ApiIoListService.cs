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
    public class ApiIoListService : ApiClientBase, IApiIoListService
    {
        public ApiIoListService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl,
              ApiConstants.ApiRouteEngineeringDbIoList, 
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<IoListDto>>> GetIoListAsync(IoListCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var ioListResponse = await MapApiEntityResponseAsync<List<IoListDto>>(
                    apiResponse.Content);
                return ioListResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<IoListDto>>(exception.Message);
            }
        }
    }
}
