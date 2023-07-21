using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        [HttpGet]
        [Route("reports")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ReportsCriteria criteria)
        {
            var dbRequest = new Request<ReportsCriteria>(criteria);
            var approvers = await _reportsService.GetReportsAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("reports/{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _reportsService.GetReportAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        [Route("reports")]
        public async Task<IActionResult> CreateAsync([FromBody] ReportCreateDto payload)
        {
            var entity = await _reportsService.CreateReportAsync(payload);
            return Ok(entity);
        }

        [HttpPut]
        [Route("reports/{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ReportUpdateDto payload)
        {
            var entity = await _reportsService.UpdateReportAsync(id, payload);
            return Ok(entity);
        }

        [HttpDelete]
        [Route("reports/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var entity = await _reportsService.DeleteReportAsync(id);
            return Ok(entity);
        }

        /// <summary>
        /// Generate report by id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Report payload for filtering</param>
        [HttpPost]
        [Route("reports/{id}/generate")]
        [ProducesResponseType(typeof(Response<ReportGenerateResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GenerateReportAsync(Guid id, [FromBody] ReportGenerateRequestDto payload)
            => Ok(await _reportsService.GenerateAsync(id, payload));

        /// <summary>
        /// Generate and export report by id and provided query information
        /// </summary>
        /// <param name="id">Report Id to generate</param>
        /// <param name="payload">Report payload for filtering and exporting information</param>
        [HttpPost]
        [Route("reports/{id}/export")]
        [ProducesResponseType(typeof(Response<ReportExportResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ExportReportAsync(Guid id, [FromBody] ReportExportRequestDto payload)
            => Ok(await _reportsService.ExportAsync(id, payload));

        /// <summary>
        /// Gets the list of report templates
        /// </summary>
        [HttpGet]
        [Route("reports/templates")]
        [ProducesResponseType(typeof(Response<List<ReportTemplateDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetReportTemplatesAsync()
            => Ok(await _reportsService.GetReportTemplatesAsync());
    }
}
