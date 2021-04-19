using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiCompanyService
        : ApiClientFactoryBase<CompanyDto,
            CompanyDetailsDto,
            CompanyCreateDto,
            CompanyUpdateDto,
            CompaniesCriteria>,
        IApiCompanyService
    {
        private readonly ILogger<ApiCompanyService> _logger;

        public ApiCompanyService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiCompanyService> logger) :
                base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteCompanies)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync(Guid id)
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
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<HolidayDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> SearchSettingsAsync(
            Guid id,
            CompanySettingsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/settings/search";
                var apiResponse = await ApiHttpClient().PostAsync(paging.ToParameterString(apiEndpoint),
                    SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/settings";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, SerializeRequestPayload(payload));

            return apiResponse.IsSuccessStatusCode ?
                await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
        }
    }
}
