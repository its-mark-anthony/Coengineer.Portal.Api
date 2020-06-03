using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTimeoffService : ApiClientBase, IApiTimeoffService
    {
        private readonly ILogger<ApiTimeoffService> _logger;

        public ApiTimeoffService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, apiConfig.TimeoffUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync(request.ToParameterQueryString("/timeoffs"));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));
                }
                return await MapApiCollectionResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync($"/timeoffs/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto dto)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timeoffs", SerializeRequestPayload(dto));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, "timeoffs"));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto dto)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PutAsync($"/timeoffs/{ id }", SerializeRequestPayload(dto));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/timeoffs/cancel/{ id }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "timeoffs/cancel", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient.DeleteAsync($"/timeoffs/{ id }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDto>(exception.Message);
            }
        }
    }
}
