using Coengineer.Portal.BackgroundJob;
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

        private readonly IServiceProvider _serviceProvider;
        private readonly IReportGenerateDirector _reportGenerateDirector;
        private readonly IBackgroundJobEventBus _backgroundJobService;

        public ApiReportService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,
            IServiceScopeFactory serviceScopeFactory,

            IBackgroundJobEventBus backgroundJobService,
            IReportGenerateDirector reportGenerateDirector)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteReports,
                httpClient, 
                serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _backgroundJobService = backgroundJobService;
            _reportGenerateDirector = reportGenerateDirector;
        }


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
                var apiEndPoint = $"/{ ApiRoute }{criteria.ToQueryParameter() }";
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
                // Get report details
                var reportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ApiRoute}/{id}");
                if (!reportResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorEntityResponse<ReportGenerateResponseDto>(reportResponse.ReasonPhrase);
                }

                // Get the associated factory to be converted based on provided report details
                var reportDetails = await MapApiEntityResponseAsync<ReportDetailsDto>(reportResponse.Content);
                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(_serviceProvider, reportDetails.Data, payload)
                    .GetReportGenerateFactory();

                // Execute the generate on director
                //var reportDirector = new ReportGenerateDirector(reportGenerate);
                _reportGenerateDirector.SetReportGenerate(reportGenerate);
                var generatedReportViewTable = await _reportGenerateDirector.GenerateViewTableAsync();

                var generatedReportResponse = new ReportGenerateResponseDto() { Entities = generatedReportViewTable.DataRecords };
                return Response<ReportGenerateResponseDto>.Success(generatedReportResponse, generatedReportViewTable.TotalCount);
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
                // Validate File Type to be outputted
                if (payload.FileType == FileType.None)
                {
                    return Response<JobSummaryDto>.Success(new JobSummaryDto());
                }

                // Get report details
                var reportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ApiRoute}/{id}");
                if (!reportResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorEntityResponse<JobSummaryDto>(reportResponse.ReasonPhrase);
                }

                // Get the associated factory to be converted based on provided report details
                var reportGenerateRequest = new ReportGenerateRequestDto()
                {
                    FilterRequest = payload.FilterRequest
                };
                var reportDetails = await MapApiEntityResponseAsync<ReportDetailsDto>(reportResponse.Content);
                var reportGenerate = ReportGenerateFactory
                    .InitializeFactories(_serviceProvider, reportDetails.Data, reportGenerateRequest)
                    .GetReportGenerateFactory();

                // Execute export generate on director
                var jobSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = payload.ReferenceObject
                };

                _reportGenerateDirector.SetReportGenerate(reportGenerate);

                var backgroundJobRequest = new ExportReportBackgroundJob()
                {
                    ReportId = reportDetails.Data.Id,
                    FileType = payload.FileType,
                    JobSummary = jobSummary
                };
                _backgroundJobService.Publish(backgroundJobRequest);

                return Response<JobSummaryDto>.Success(jobSummary);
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

        public async Task<Response<bool>> DeleteReportAsync(
            Guid id)
        {
            return await DeleteEntityAsync<bool>(id);
        }
    }
}
