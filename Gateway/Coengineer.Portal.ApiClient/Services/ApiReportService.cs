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
        private readonly ReportGenerator _reportGenerator;

        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiReportService> logger,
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

            _reportGenerator = new ReportGenerator();
            _reportGenerator.AddRange(
                new[] {
                    new KeyValuePair<ModuleCode, ReportContextBase>(
                        ModuleCode.Timesheet,
                        new TimesheetReportContext(
                            mapper,
                            _apiUsersService,
                            _apiProjectService,
                            _apiTimesheetService)),
                    new KeyValuePair<ModuleCode, ReportContextBase>(
                        ModuleCode.Timeoff,
                        new TimeoffReportContext(
                            mapper,
                            _apiUsersService,
                            _apiTimeoffService))
                });
        }

        public async Task<Response<ReportDetailsDto>> GetReportAsync(
            Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ ApiRoute }/{id}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                var report = await MapApiEntityResponseAsync<ReportDetailsDto>(apiResponse.Content);
                var reportModuleCode = report.Data.Module.Code;
                var reportFilters = report.Data.ReportFilterColumnGroups
                    .SelectMany(filterGroup => filterGroup.ReportFilters)
                    .Where(filter => filter.Column.Type == DataType.Option);

                var optionGenerator = new OptionGenerator(
                    reportModuleCode,
                    _apiUsersService,
                    _apiProjectService,
                    _apiTimeoffService,
                    _apiTimesheetService);
                foreach (var reportFilter in reportFilters)
                {
                    reportFilter.Options = await optionGenerator.GetOptionsAsync(
                        reportFilter.Column.EntityType,
                        reportFilter.Column.Field);
                }

                return report;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<GenerateReportResponseDto>> GenerateAsync(
            Guid id,
            GenerateReportRequestDto payload)
        {
            // Get Report via Report ID
            var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
            if (!getReportResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

            var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
            var reportData = await _reportGenerator.GenerateAsync(report.Module.Code, payload.Data, report);
            return Response<GenerateReportResponseDto>.Success(reportData);
        }

        public async Task<Response<ExportReportResponseDto>> ExportAsync(
            Guid id,
            ExportReportRequestDto payload)
        {
            if (payload.FileType == FileType.None)
                return Response<ExportReportResponseDto>.Success(new ExportReportResponseDto());

            // Get Report via Report ID
            var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
            if (!getReportResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

            var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
            DataTable reportTable = await _reportGenerator.GenerateTableAsync(
                report.Module.Code,
                payload.Data,
                report);

            var fileBytes = ReportUtility.Export(payload.FileType, reportTable);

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

        public async Task<Response<List<ModuleTemplateDto>>> SearchModuleTemplatesAsync(
            ModuleTemplatesCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ModuleTemplatesCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/module-templates/search";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(apiCriteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ModuleTemplateDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ModuleTemplateDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return MapApiErrorCollectionResponse<ModuleTemplateDto>(ex.Message);
            }
        }

        public async Task<Response<List<ReportDto>>> SearchReportsAsync(
            ReportsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ReportsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(apiEndPoint,
                    SerializeRequestPayload(apiCriteria));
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
