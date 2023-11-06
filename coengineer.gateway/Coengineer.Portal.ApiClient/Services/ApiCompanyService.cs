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
    public class ApiCompanyService : ApiClientBase, IApiCompanyService
    {
        public ApiCompanyService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteCompanies, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<List<HolidayDto>>> GetHolidaysAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/holidays";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<HolidayDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<HolidayDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<HolidayDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetSettingsAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/settings";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/settings/{settingId}";
                var apiResponse = await ApiHttpClient().PutAsync(apiEndPoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }
    }
}
