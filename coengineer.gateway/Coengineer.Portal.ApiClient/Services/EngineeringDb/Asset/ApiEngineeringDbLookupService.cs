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
    public class ApiEngineeringDbLookupService : ApiClientBase, IApiEngineeringDbLookupService
    {
        public ApiEngineeringDbLookupService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.EngineeringDbUrl, 
              ApiConstants.ApiRouteEngineeringDbLookup,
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

        public async Task<Response<List<DeviceModelDto>>> GetDeviceModelsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/models";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var modelOptionResponse = await MapApiEntityResponseAsync<List<DeviceModelDto>>(
                    apiResponse.Content);
                return modelOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceModelDto>>(exception.Message);
            }
        }

        public async Task<Response<List<TagDto>>> GetTagsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/tags";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var typeOptionResponse = await MapApiEntityResponseAsync<List<TagDto>>(
                    apiResponse.Content);
                return typeOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TagDto>>(exception.Message);
            }
        }

        public async Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/types";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var typeOptionResponse = await MapApiEntityResponseAsync<List<DeviceTypeDto>>(
                    apiResponse.Content);
                return typeOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<DeviceTypeDto>>(exception.Message);
            }
        }

        public async Task<Response<List<JunctionBoxNumberDto>>> GetJunctionBoxNumbersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/junctions";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var junctionOptionResponse = await MapApiEntityResponseAsync<List<JunctionBoxNumberDto>>(
                    apiResponse.Content);
                return junctionOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<JunctionBoxNumberDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ManufacturerDto>>> GetManufacturersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/manufacturers";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var manufacturerOptionResponse = await MapApiEntityResponseAsync<List<ManufacturerDto>>(
                    apiResponse.Content);
                return manufacturerOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ManufacturerDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ReferenceDocumentDto>>> GetReferenceDocumentsAsync
            (ReferenceDocumentCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/documents{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var documentOptionResponse = await MapApiEntityResponseAsync<List<ReferenceDocumentDto>>(
                    apiResponse.Content);
                return documentOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ReferenceDocumentDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ReferenceDocumentTypeDto>>> GetReferenceDocumentTypesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/document-types";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var documentTypeOptionResponse = await MapApiEntityResponseAsync<List<ReferenceDocumentTypeDto>>(
                    apiResponse.Content);
                return documentTypeOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ReferenceDocumentTypeDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ServiceZoneDto>>> GetServiceZonesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/zones";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var zoneOptionResponse = await MapApiEntityResponseAsync<List<ServiceZoneDto>>(
                    apiResponse.Content);
                return zoneOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ServiceZoneDto>>(exception.Message);
            }
        }

        public async Task<Response<List<SkidNumberDto>>> GetSkidNumbersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/skids";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var skidOptionResponse = await MapApiEntityResponseAsync<List<SkidNumberDto>>(
                    apiResponse.Content);
                return skidOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<SkidNumberDto>>(exception.Message);
            }
        }

        public async Task<Response<List<StandNumberDto>>> GetStandNumbersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/stands";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var standOptionResponse = await MapApiEntityResponseAsync<List<StandNumberDto>>(
                    apiResponse.Content);
                return standOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<StandNumberDto>>(exception.Message);
            }
        }

        public async Task<Response<List<SubsystemCodeDto>>> GetSubsystemCodesAsync(SubsystemCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/subsystems{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var subsystemOptionResponse = await MapApiEntityResponseAsync<List<SubsystemCodeDto>>(
                    apiResponse.Content);
                return subsystemOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<SubsystemCodeDto>>(exception.Message);
            }
        }

        public async Task<Response<List<SystemCodeDto>>> GetSystemCodesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/systems";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, apiEndPoint));

                var systemOptionResponse = await MapApiEntityResponseAsync<List<SystemCodeDto>>(
                    apiResponse.Content);
                return systemOptionResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<SystemCodeDto>>(exception.Message);
            }
        }
    }
}
