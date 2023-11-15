using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Report controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="reportsService">Report Service</param>
        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        /// <summary>
        /// Gets the list of reports
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("reports")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync([FromQuery] ReportsCriteriaDto criteria)
        {
            var approvers = await _reportsService.GetReportsAsync(criteria);
            return Ok(approvers);
        }

        /// <summary>
        /// Gets the report details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("reports/{id}")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<ReportDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _reportsService.GetReportAsync(id);
            return Ok(entity);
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
            var entity = await _reportsService.CreateReportAsync(payload);
            return Ok(entity);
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
            var entity = await _reportsService.UpdateReportAsync(id, payload);
            return Ok(entity);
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
            var entity = await _reportsService.DeleteReportAsync(id);
            return Ok(entity);
        }

        /// <summary>
        /// Gets the list of report templates
        /// </summary>
        [HttpGet]
        [Route("reports/templates")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ReportTemplateDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetReportTemplatesAsync()
            => Ok(await _reportsService.GetReportTemplatesAsync());
    }
}
