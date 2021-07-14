using AutoMapper;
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
    public class ApiCompanyService : ApiClientBase, IApiCompanyService
    {
        public ApiCompanyService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiCompanyService> logger) :
                base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteCompanies, mapper, logger)
        {
        }

        public async Task<Response<CompanyDetailsDto>> GetCompanyAsync(
            Guid id,
            ApiRequester requester)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<CompanyDetailsDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<CompanyDetailsDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<CompanyDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<CompanyDto>>> SearchCompaniesAsync(
            CompaniesCriteria criteria,
            ApiRequester requester)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient(requester).PostAsync(apiEndPoint,
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<CompanyDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<CompanyDto>(exception.Message);
            }
        }

        public async Task<Response<List<CompanyDto>>> SearchCompaniesAsync(
            CompaniesCriteriaDto criteria,
            ApiRequester requester)
        {
            var apiCriteria = Mapper.Map<CompaniesCriteria>(criteria);
            return await SearchCompaniesAsync(apiCriteria, requester);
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
