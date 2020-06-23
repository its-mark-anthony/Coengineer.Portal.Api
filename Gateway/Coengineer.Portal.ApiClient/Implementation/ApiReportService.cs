using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientBase, IApiReportService
    {
        private readonly ILogger<ApiReportService> _logger;

        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<ReportDto>> CreateReportAsync(ReportCreateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/reports", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, "timeoffs"));

                return await MapApiEntityResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ReportDto>> DeleteReportAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().DeleteAsync($"/reports/{ id }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, "reports", id));

                return await MapApiEntityResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ReportDto>> GetReportAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/reports/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "reports", id));

                return await MapApiEntityResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ReportDto>> GetReportsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString("/reports"));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "reports"));
                }
                return await MapApiCollectionResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ReportDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ReportDto>> UpdateReportAsync(Guid id, ReportUpdateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PutAsync($"/reports/{ id }", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "reports", id));

                return await MapApiEntityResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDto>(exception.Message);
            }
        }
    }
}
