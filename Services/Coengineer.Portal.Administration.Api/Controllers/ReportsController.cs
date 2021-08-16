using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ReportsCriteria criteria)
        {
            var dbRequest = new Request<ReportsCriteria>(criteria);
            var approvers = await _reportsService.GetReportsAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _reportsService.GetReportAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ReportCreateDto payload)
        {
            var entity = await _reportsService.CreateReportAsync(payload);
            return Ok(entity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ReportUpdateDto payload)
        {
            var entity = await _reportsService.UpdateReportAsync(id, payload);
            return Ok(entity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var entity = await _reportsService.DeleteReportAsync(id);
            return Ok(entity);
        }

        [HttpGet]
        [Route("module-templates")]
        public async Task<IActionResult> GetAllModuleTemplatesAsync(
            [FromQuery] ModuleTemplatesCriteria criteria)
        {
            var dbRequest = new Request<ModuleTemplatesCriteria>(criteria);
            var approvers = await _reportsService.GetModuleTemplatesAsync(dbRequest);
            return Ok(approvers);
        }
    }
}
