using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientBase, IApiReportService
    {
        private readonly IApiUserService _apiUsersService;
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IApiTimeoffService _apiTimeoffService;
        private readonly IServiceProvider _serviceProvider;

        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiReportService> logger,
            IServiceProvider serviceProvider,
            IApiUserService apiUsersService,
            IApiProjectService apiProjectService,
            IApiTimesheetService apiTimesheetService,
            IApiTimeoffService apiTimeoffService) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReports, mapper, logger)
        {
            _apiUsersService = apiUsersService;
            _apiProjectService = apiProjectService;
            _apiTimesheetService = apiTimesheetService;
            _apiTimeoffService = apiTimeoffService;
            _serviceProvider = serviceProvider;
        }

        public async Task<Response<List<ReportTemplateDto>>> GetReportTemplatesAsync(
            ReportTemplatesCriteriaDto criteria)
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
                    await optionFactory.ExecuteFilterGroupOptionUpdateAsync(reportDetails.Data?.ReportFilterGroups);
                }
                return reportDetails;

                //var apiEndpoint = $"/{ ApiRoute }/{id}";
                //var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndpoint);
                //if (!apiResponse.IsSuccessStatusCode)
                //    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                //var report = await MapApiEntityResponseAsync<ReportDetailsDto>(apiResponse.Content);
                //var reportModuleCode = report.Data.Module.Code;
                //var reportFilters = report.Data.ReportFilterColumnGroups
                //    .SelectMany(filterGroup => filterGroup.ReportFilters)
                //    .Where(filter => filter.Column.Type == DataType.Option);

                //var optionGenerator = new OptionGenerator(
                //    reportModuleCode,
                //    _apiUsersService,
                //    _apiProjectService,
                //    _apiTimeoffService,
                //    _apiTimesheetService);
                //foreach (var reportFilter in reportFilters)
                //{
                //    reportFilter.Options = await optionGenerator.GetOptionsAsync(
                //        reportFilter.Column.EntityType,
                //        reportFilter.Column.Field);
                //}

                //return report;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<ReportGenerateResponseDto>> GenerateAsync(Guid id, ReportGenerateRequestDto payload)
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
                var reportDirector = new ReportGenerateDirector(reportGenerate);
                var generatedReportViewTable = await reportDirector.GenerateViewTable();

                var generatedReportResponse = new ReportGenerateResponseDto(){ Entities = generatedReportViewTable.DataRecords };
                return Response<ReportGenerateResponseDto>.Success(generatedReportResponse, generatedReportViewTable.TotalCount);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportGenerateResponseDto>(exception.Message);
            }
        }

        public async Task<Response<ExportReportResponseDto>> ExportAsync(
            Guid id,
            ExportReportRequestDto payload)
        {
            if (payload.FileType == FileType.None)
                return Response<ExportReportResponseDto>.Success(new ExportReportResponseDto());

            // TODO(apascual): Adjust this outputing of data

            // Get Report via Report ID
            var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
            if (!getReportResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

            var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
            //DataTable reportTable = await _reportGenerator.GenerateTableAsync(
            //    ModuleCode.Administration,
            //    payload.Data,
            //    report);

            var fileBytes = ReportUtility.Export(payload.FileType, null);

            try
            {
                var exportFileDto = new ExportReportResponseDto()
                {
                    FileType = payload.FileType,
                    FileName = @$"{ report.Name.ToPascalCase() }_{ Guid.NewGuid() }",
                    FileBytes = Convert.ToBase64String(fileBytes)
                };

                return Response<ExportReportResponseDto>.Success(exportFileDto);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return MapApiErrorEntityResponse<ExportReportResponseDto>(ex.Message);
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
