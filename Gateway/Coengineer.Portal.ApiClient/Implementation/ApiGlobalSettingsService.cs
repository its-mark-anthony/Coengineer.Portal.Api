using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiGlobalSettingsService
        : ApiClientFactoryBase<GeneralSettingsDto,
            GeneralSettingsDto,
            GeneralSettingsCreateDto,
            GeneralSettingsUpdateDto,
            GeneralSettingsCriteria>, IApiGlobalSettingsService
    {
        private readonly ILogger<ApiGlobalSettingsService> _logger;

        public ApiGlobalSettingsService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiGlobalSettingsService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteGlobalSettings)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<HolidayDto>> GetHolidaysAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/calendar/holidays";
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
    }
}
