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
    public class ApiAssetService : ApiClientBase, IApiAssetService
    {
        public ApiAssetService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl,
              ApiConstants.ApiRouteEngineeringDbAssets, 
              httpClient,
              serviceProvider)
        { }

        public async Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetResponse = await MapApiEntityResponseAsync<List<DeviceDto>>(
                    apiResponse.Content);
                return assetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceDto>>(exception.Message);
            }
        }

        public async Task<Response<DeviceDto>> GetAssetAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var assetResponse = await MapApiEntityResponseAsync<DeviceDto>(apiResponse.Content);
                return assetResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<DeviceDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateAssetAsync(AssetCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, AssetCreateDto>(payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateAssetAsync(Guid id, AssetUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, AssetUpdateDto>(id, payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchAssetAsync(
            Guid id,
            AssetPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, AssetPatchDto>(id, payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateAssetReferenceDocumentAsync(
            Guid id, DeviceReferenceDocumentSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/documents";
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

        public async Task<Response<IdResponseDto>> CreateTagAsync(TagSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/tag";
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

        public async Task<Response<IdResponseDto>> CreateDeviceTypeAsync(DeviceTypeSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/type";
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

        public async Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(
            Guid id, DeviceTypeIoSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/type/{id}/ios";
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

        public async Task<Response<IdResponseDto>> CreateDeviceModelAsync(DeviceModelSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/model";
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

        public async Task<Response<IdResponseDto>> CreateManufacturerAsync(ManufacturerSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/manufacturer";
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

        public async Task<Response<IdResponseDto>> CreateJunctionBoxNumberAsync(JunctionBoxNumberSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/junction";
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

        public async Task<Response<IdResponseDto>> CreateReferenceDocumentAsync(ReferenceDocumentSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/document";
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

        public async Task<Response<IdResponseDto>> CreateReferenceDocumentTypeAsync(ReferenceDocumentTypeSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/document-type";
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

        public async Task<Response<IdResponseDto>> CreateServiceZoneAsync(ServiceZoneSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/zone";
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

        public async Task<Response<IdResponseDto>> CreateSkidNumberAsync(SkidNumberSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/skid";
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

        public async Task<Response<IdResponseDto>> CreateStandNumberAsync(StandNumberSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/stand";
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

        public async Task<Response<IdResponseDto>> CreateSubsystemCodeAsync(SubsystemCodeSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/subsystem";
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

        public async Task<Response<IdResponseDto>> CreateSystemCodeAsync(SystemCodeSaveDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/system";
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
