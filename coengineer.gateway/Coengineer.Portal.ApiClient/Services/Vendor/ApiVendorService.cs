using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiVendorService : ApiClientBase, IApiVendorService
    {
        public ApiVendorService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteVendors, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<IdResponseDto>> PatchVendorAsync(
             Guid id,
             VendorPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, VendorPatchDto>(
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
