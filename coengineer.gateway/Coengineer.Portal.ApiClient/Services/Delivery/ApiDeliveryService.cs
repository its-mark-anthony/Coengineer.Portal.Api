using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiDeliveryService : ApiClientBase, IApiDeliveryService
    {
        public ApiDeliveryService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteDeliveries, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<IdResponseDto>> PatchDeliveryAsync(
             Guid id,
             DeliveryPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, DeliveryPatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}
