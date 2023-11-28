using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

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

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<VendorDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<VendorDto>(exception.Message);
            }
        }

        public async Task<Response<VendorDto>> GetVendorAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, id));

                return await MapApiEntityResponseAsync<VendorDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<VendorDto>(exception.Message);
            }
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

        public async Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, VendorCreateDto>(payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception, $"Error on creating new vendor.");
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}
