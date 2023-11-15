using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Report controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ReportsController : ApiControllerBase
    {
        private readonly IApiReportService _apiReportService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiReportService">API Report Service</param>
        public ReportsController(
            IMapper mapper,
            ILogger<ReportsController> logger,
            IApiReportService apiReportService)
            : base(logger, mapper)
        {
            _apiReportService = apiReportService;
        }

        /// <summary>
        /// Gets the list of reports
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("reports")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ReportsCriteriaDto criteria)
        {
            var response = await _apiReportService.GetReportsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the report details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("reports/{id}")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiReportService.GetReportAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the report
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("reports")]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] ReportCreateDto payload)
        {
            var response = await _apiReportService.CreateReportAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the report by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("reports/{id}")]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ReportUpdateDto payload)
        {
            var response = await _apiReportService.UpdateReportAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the report by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("reports/{id}")]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiReportService.DeleteReportAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Generate report by id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Report payload for filtering</param>
        [HttpPost]
        [Route("reports/{id}/generate")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(Response<ReportGenerateResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateReportAsync(
            Guid id,
            [FromBody] ReportGenerateRequestDto payload)
        {
            var response = await _apiReportService.GenerateAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Generate and export report by id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Report payload for filtering and exporting information</param>
        [HttpPost]
        [Route("reports/{id}/export")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(Response<ReportExportResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ExportReportAsync(
            Guid id,
            [FromBody] ReportExportRequestDto payload)
        {
            var response = await _apiReportService.ExportAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of report templates
        /// </summary>
        [HttpGet]
        [Route("reports/templates")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportTemplateDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetReportTemplatesAsync()
        {
            var response = await _apiReportService.GetReportTemplatesAsync();
            return ApiResponse(response);
        }
    }
}
