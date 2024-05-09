using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiSettingService : ApiClientBase, IApiSettingService
    {
        public ApiSettingService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteSettings,
              httpClient,
              serviceProvider)
        {
        }

        public async Task<Response<SettingUserDto>> GetUserSettingAsync()
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/user";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<SettingUserDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<SettingUserDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchUserSettingAsync(SettingUserPatchDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/user";
                var response = await ApiHttpClient().PatchAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<SettingCompanyDto>> GetCompanySettingAsync()
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/company";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<SettingCompanyDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<SettingCompanyDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchCompanySettingAsync(SettingCompanyPatchDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/company";
                var response = await ApiHttpClient().PatchAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        #region Company Setting Logo
        /// <inheritdoc/>
        public async Task<Response<AttachmentDto>> GetCompanySettingLogoAsync()
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/company/logo";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> UploadCompanySettingLogoAsync(AttachmentRequestDto payload)
        {
            try
            {
                var route = $"/{ApiRoute}/company/logo";
                var response = await ApiHttpClient().PostAsync(route, SerializeRequestPayload(payload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<Response<IdResponseDto>> RemoveCompanySettingLogoAsync()
        {
            try
            {
                var route = $"/{ApiRoute}/company/logo";
                var response = await ApiHttpClient().DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }
        #endregion
    }
}
