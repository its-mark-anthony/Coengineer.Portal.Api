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
        ReportUpdateDto>, IApiReportService
    {
        private readonly ILogger<ApiReportService> _logger;
        private readonly IApiUserService _apiUsersService;
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IApiTimeoffService _apiTimeoffService;
        private readonly ReportGenerator _reportGenerator;


        public ApiReportService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiReportService> logger,
            IApiUserService apiUsersService,
            IApiTimesheetService apiTimesheetService,
            IApiTimeoffService apiTimeoffService,
            IMapper mapper) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteReports)
        {
            _logger = logger;
            _apiUsersService = apiUsersService;
            _apiTimesheetService = apiTimesheetService;
            _apiTimeoffService = apiTimeoffService;

            _reportGenerator = new ReportGenerator();
            _reportGenerator.AddRange(
                new [] {
                    new KeyValuePair<ModuleCode, ReportContextBase>(ModuleCode.Timesheet, new TimesheetReportContext(mapper, _apiUsersService, _apiTimesheetService)),
                    new KeyValuePair<ModuleCode, ReportContextBase>(ModuleCode.Timeoff, new TimeoffReportContext(mapper, _apiUsersService, _apiTimeoffService))
                });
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

            return new ServiceEntityResponse<GenerateReportResponseDto>(
                await _reportGenerator.GenerateAsync(
                    report.Module.Code,
                    payload.Data,
                    report,
                    paging));
        }

        public async Task<ServiceEntityResponse<ExportReportResponseDto>> ExportAsync(Guid id, ExportReportRequestDto payload)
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
                    FileName = @$"{ report.Name.ToPascalCase() }_{
                    Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                    .InUtc().LocalDateTime.ToString(ApiConstants.DefaultDocumentDateTimeFormat, null) }",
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
    }
}
