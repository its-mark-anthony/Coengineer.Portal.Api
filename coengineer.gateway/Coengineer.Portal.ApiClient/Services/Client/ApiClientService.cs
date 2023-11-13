using Coengineer.Portal.BackgroundJob;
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
    public class ApiClientService : ApiClientBase, IApiClientService
    {
        public ApiClientService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteClients,
                httpClient,
                serviceProvider)
        { }

        public async Task<Response<List<ClientDto>>> GetClientsAsync(ClientsCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ ApiRoute }{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ClientDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ClientDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ClientDto>(exception.Message);
            }
        }

        public async Task<Response<ClientDto>> GetClientAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ClientDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientAsync(ClientCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, ClientCreateDto>(
                    payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        
        public async Task<Response<IdResponseDto>> UpdateClientAsync(Guid id, ClientUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, ClientUpdateDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> DeleteClientAsync(Guid id)
        {
            try
            {
                return await DeleteEntityAsync<IdResponseDto>(id, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}
