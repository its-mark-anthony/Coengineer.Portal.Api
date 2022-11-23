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
    public class ApiCableService : ApiClientBase, IApiCableService
    {
        public ApiCableService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl,
              ApiConstants.ApiRouteEngineeringDbCables, 
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<CableDto>>> GetCablesAsync(CableCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetResponse = await MapApiEntityResponseAsync<List<CableDto>>(
                    apiResponse.Content);
                return assetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<CableDto>>(exception.Message);
            }
        }
    }
}
