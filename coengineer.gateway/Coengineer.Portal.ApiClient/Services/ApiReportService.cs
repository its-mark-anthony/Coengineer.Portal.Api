using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientBase, IApiReportService
    {
        public ApiReportService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteReports,
                httpClient, 
                serviceProvider)
        { }

        public async Task<Response<List<ReportTemplateDto>>> GetReportTemplatesAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/templates";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ReportTemplateDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ReportTemplateDto>(exception.Message);
            }
        }

        public async Task<Response<List<ReportDto>>> GetReportsAsync(
            ReportsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ReportsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ReportDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ReportDto>(exception.Message);
            }
        }

        public async Task<Response<ReportDetailsDto>> GetReportAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    return MapApiErrorEntityResponse<ReportDetailsDto>(apiResponse.ReasonPhrase);

                return await MapApiEntityResponseAsync<ReportDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<ReportGenerateResponseDto>> GenerateAsync(
            Guid id,
            ReportGenerateRequestDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/generate";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    return MapApiErrorEntityResponse<ReportGenerateResponseDto>(apiResponse.ReasonPhrase);

                return await MapApiEntityResponseAsync<ReportGenerateResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportGenerateResponseDto>(exception.Message);
            }
        }

        public async Task<Response<JobSummaryDto>> ExportAsync(
            Guid id,
            ReportExportRequestDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/export";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(apiEndPoint,
                    SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<JobSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<ReportDetailsDto>> CreateReportAsync(
            ReportCreateDto payload)
        {
            return await CreateEntityAsync<ReportDetailsDto, ReportCreateDto>(payload, ApiRequester.Admin);
        }


        public async Task<Response<ReportDetailsDto>> UpdateReportAsync(
            Guid id,
            ReportUpdateDto payload)
        {
            return await UpdateEntityAsync<ReportDetailsDto, ReportUpdateDto>(id, payload, ApiRequester.Admin);
        }

        public async Task<Response<ReportDetailsDto>> DeleteReportAsync(
            Guid id)
        {
            return await DeleteEntityAsync<ReportDetailsDto>(id);
        }
    }
}
