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
using NodaTime;

namespace Coengineer.Portal.ApiClient
{
    public class ApiReportService : ApiClientFactoryBase<
        ReportDto,
        ReportDetailsDto,
        ReportCreateDto,
        ReportUpdateDto,
        ReportsCriteria>, IApiReportService
    {
        private readonly ILogger<ApiReportService> _logger;
        private readonly IApiUserService _apiUsersService;
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IApiTimeoffService _apiTimeoffService;
        private readonly ReportGenerator _reportGenerator;

        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportService> logger,
            IApiUserService apiUsersService,
            IApiProjectService apiProjectService,
            IApiTimesheetService apiTimesheetService,
            IApiTimeoffService apiTimeoffService,
            IMapper mapper) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReports)
        {
            _logger = logger;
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

        public override async Task<ServiceEntityResponse<ReportDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ ApiRoute }/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ReportDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<GenerateReportResponseDto>> GenerateAsync(
            Guid id,
            GenerateReportRequestDto payload,
            Paging paging)
        {
            // Get Report via Report ID
            var getReportResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/{ ApiRoute }/{ id }");
            if (!getReportResponse.IsSuccessStatusCode)
                throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

            var report = MapApiEntityResponseAsync<ReportDetailsDto>(getReportResponse.Content).Result.Data;
            var reportData = await _reportGenerator.GenerateAsync(report.Module.Code, payload.Data, report, paging);
            return new ServiceEntityResponse<GenerateReportResponseDto>(reportData);
        }

        public async Task<ServiceEntityResponse<ExportReportResponseDto>> ExportAsync(
            Guid id,
            ExportReportRequestDto payload)
        {
            if (payload.FileType == FileType.None)
                return new ServiceEntityResponse<ExportReportResponseDto>(new ExportReportResponseDto());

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
                    FileName = @$"{ report.Name.ToPascalCase() }_{ Guid.NewGuid().ToString() }",
                    FileBytes = Convert.ToBase64String(fileBytes)
                };

                return new ServiceEntityResponse<ExportReportResponseDto>(exportFileDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return MapApiErrorEntityResponse<ExportReportResponseDto>(ex.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ModuleTemplateDto>> SearchModuleTemplatesAsync(
            ModuleTemplatesCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/module-templates/search";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(paging.ToParameterString(apiEndPoint), SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ModuleTemplateDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ModuleTemplateDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return MapApiErrorCollectionResponse<ModuleTemplateDto>(ex.Message);
            }
        }
    }
}
