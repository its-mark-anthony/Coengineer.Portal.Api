using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Report controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteReports)]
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
        /// Search the list of reports
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ReportsCriteriaDto criteria)
        {
            var response = await _apiReportService.SearchReportsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the report details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportDetailsDto>>), (int)HttpStatusCode.OK)]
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
        [Route("{id}")]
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
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.OK)]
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
        [Route("{id}/generate")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(Response<GenerateReportResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateReportAsync(
            Guid id,
            [FromBody] GenerateReportRequestDto payload)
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
        [Route("{id}/export")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(Response<ExportReportResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ExportReportAsync(
            Guid id,
            [FromBody] ExportReportRequestDto payload)
        {
            var response = await _apiReportService.ExportAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the list of all module report templates
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("module-templates/search")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ModuleTemplateDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTemplatesAsync(
            [FromBody] ModuleTemplatesCriteriaDto criteria)
        {
            var response = await _apiReportService.SearchModuleTemplatesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
