using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientBase, IApiReportService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IBackgroundJobService _backgroundJobService;
        private readonly IReportGenerateDirector _reportGenerateDirector;
        private readonly IApiAttachmentService _attachmentService;

        public ApiReportService(
            IServiceProvider serviceProvider,
            IBackgroundJobService backgroundJobService,
            IReportGenerateDirector reportGenerateDirector,
            IApiAttachmentService attachmentService,

            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiReportService> logger) :
          base(httpClient,
              httpClientOptions,
              apiConfig.AdministrationUrl,
              ApiConstants.ApiRouteReports,
              mapper,
              logger)
        {
            _serviceProvider = serviceProvider;
            _backgroundJobService = backgroundJobService;
            _reportGenerateDirector = reportGenerateDirector;
            _attachmentService = attachmentService;
        }

        public async Task<Response<List<ReportTemplateDto>>> GetReportTemplatesAsync()
        {
            try
            {
                var reportTemplates = new List<ReportTemplateDto>();
                var reportTemplateInstances = ReportTemplateFactory.GetReportTemplateInstances();

                reportTemplateInstances?.ForEach(reportTemplateInstance =>
                {
                    var reportTemplateDirector = new ReportTemplateDirector(reportTemplateInstance);
                    var reportTemplate = reportTemplateDirector.GenerateTemplate();
                    reportTemplates.Add(reportTemplate.GetReportTemplate());
                });

                var response = Response<List<ReportTemplateDto>>.Success(reportTemplates);
                return await Task.Run(() => response);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return MapApiErrorCollectionResponse<ReportTemplateDto>(ex.Message);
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
                {
                    return MapApiErrorEntityResponse<ReportDetailsDto>(apiResponse.ReasonPhrase);
                }

                // Execute the population of filter options
                var reportDetails = await MapApiEntityResponseAsync<ReportDetailsDto>(apiResponse.Content);
                var optionFactory = ReportOptionFactory
                    .InitializeFactories(_serviceProvider)
                    .GetReportOptionFactory(reportDetails.Data?.EntityType ?? EntityType.None);
                if (optionFactory != null)
                {
                    await optionFactory.ExecuteFilterGroupOptionUpdateAsync(reportDetails.Data?.ReportFilters);
                }
                return reportDetails;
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
                var reportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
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
                var reportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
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
                // TODO(apascual): Need to find a way on how to pass the id of Job inside so we could reference it outside
                var jobSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.ReportAttachment,
                    ReferenceObject = payload.ReferenceObject
                };

                _reportGenerateDirector.SetReportGenerate(reportGenerate);
                _backgroundJobService.Enqueue(() => EnqueueExportReportAsync(
                    reportDetails.Data.Id, 
                    payload.FileType,
                    jobSummary));

                //var exportFileDto = new ReportExportResponseDto()
                //{
                //    FileType = payload.FileType,
                //    FileName = @$"{ reportDetails.Data.Name.ToPascalCase() }_{ Guid.NewGuid() }",
                //    FileBytes = Convert.ToBase64String(reportExportedFileBytes)
                //};
                return Response<JobSummaryDto>.Success(jobSummary);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return MapApiErrorEntityResponse<JobSummaryDto>(ex.Message);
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

        public async Task EnqueueExportReportAsync(
            Guid reportId,
            FileType fileType,
            dynamic referenceObject)
        {
            if (!_reportGenerateDirector.HasFactory) return;

            var reportManagerMap = new Dictionary<FileType, Func<Task<FileData>>>()
            {
                { FileType.Xlsx, _reportGenerateDirector.GenerateExcelDocumentAsync },
                { FileType.Csv, _reportGenerateDirector.GenerateCsvDocumentAsync },
                { FileType.Pdf, _reportGenerateDirector.GeneratePdfDocumentAsync }
            };

            var result = reportManagerMap.TryGetValue(fileType, out var generateOutput);
            if (!result) return;

            var fileData = await generateOutput();
            await _attachmentService.UploadAttachmentAsync(new AttachmentUploadJobDto()
            {
                EntityId = reportId,
                EntityType = EntityType.Report,
                Content = fileData.Content,
                FileName = fileData.FileName,
                ReferenceObject = referenceObject
            });
        }
    }
}
