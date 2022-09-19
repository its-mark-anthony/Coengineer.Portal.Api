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
    public class ApiDeviceTypeService : ApiClientBase, IApiDeviceTypeService
    {
        public ApiDeviceTypeService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl,
              ApiConstants.ApiRouteEngineeringDbDeviceTypes, 
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync(DeviceTypeCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var deviceTypeResponse = await MapApiEntityResponseAsync<List<DeviceTypeDto>>(
                    apiResponse.Content);
                return deviceTypeResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceTypeDto>>(exception.Message);
            }
        }

        public async Task<Response<DeviceTypeDto>> GetDeviceTypeAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var deviceTypeResponse = await MapApiEntityResponseAsync<DeviceTypeDto>(apiResponse.Content);
                return deviceTypeResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<DeviceTypeDto>(exception.Message);
            }
        }

        public async Task<Response<List<DeviceTypeIoDto>>> GetDeviceTypeIosAsync(
            Guid id, DeviceTypeIoCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/ios{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var deviceTypeIoResponse = await MapApiEntityResponseAsync<List<DeviceTypeIoDto>>(
                    apiResponse.Content);
                return deviceTypeIoResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceTypeIoDto>>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchDeviceTypeIoAsync(
            Guid id,
            DeviceTypeIoPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, DeviceTypeIoPatchDto>(id, payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(
            Guid id, DeviceTypeIoSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/ios";
                var apiResponse = await ApiHttpClient()
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
    }
}
