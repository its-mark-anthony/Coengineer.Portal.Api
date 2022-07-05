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
    public class ApiIcmdLookupService : ApiClientBase, IApiIcmdLookupService
    {
        public ApiIcmdLookupService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.IcmdUrl, 
              ApiConstants.ApiRouteElectricalLookup,
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/assets";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetOptionResponse = await MapApiEntityResponseAsync<List<DeviceDto>>(
                    apiResponse.Content);
                return assetOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceDto>>(exception.Message);
            }
        }
    }
}
