using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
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
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class ReportsController : ApiControllerBase
    {
        private readonly IApiReportService _apiReportService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiReportService">API Report Service</param>
        public ReportsController(
            ILogger<ReportsController> logger,
            IApiReportService apiReportService)
            : base(logger)
        {
            _apiReportService = apiReportService;
        }

        /// <summary>
        /// Gets the list of reports
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ReportDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.MaximumPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _apiReportService.GetEntitiesAsync(dbRequest, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the report details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiReportService.GetEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the report
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] ReportCreateDto payload)
        {
            var response = await _apiReportService.CreateEntityAsync(payload, ApiRequester.Admin);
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ReportUpdateDto payload)
        {
            var response = await _apiReportService.UpdateEntityAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the report by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ReportEdit)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiReportService.DeleteEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Generate timesheet report base from report id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Timesheet Report Payload for filtering</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpPost]
        [Route("{id}/timesheets/generate")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimesheetReportDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateTimesheetReportAsync(
            Guid id,
            [FromBody] TimesheetReportDto payload,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.MaximumPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiReportService.GenerateTimesheetReport(id, payload, paging);
            return Ok(response);
        }

        /// <summary>
        /// Generate timeoff report base from report id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Timeoff Report Payload for filtering</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpPost]
        [Route("{id}/timeoffs/generate")]
        [AuthorizePermission(PermissionCode.ReportManage)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<TimeoffReportDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateTimeoffReportAsync(
            Guid id,
            [FromBody] TimeoffReportDto payload,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.MaximumPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiReportService.GenerateTimeoffReport(id, payload, paging);
            return Ok(response);
        }

        /// <summary>
        /// Generate and export report by id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="query">Filter query</param>
        /// <param name="page">Page Number</param>
        /// <param name="pageSize">Data count per page</param>
        [HttpGet]
        [Route("{id}/export")]
        public async Task<IActionResult> ExportAsync(
            Guid id,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest(query, page, pageSize);

            return Ok();
        }
    }
}
