using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ReportsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ReportsCriteria>(criteria, page, pageSize);
            var approvers = await _reportsService.GetEntitiesAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _reportsService.GetEntityAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ReportCreateDto payload)
        {
            var entity = await _reportsService.CreateEntityAsync(payload);
            return Ok(entity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ReportUpdateDto payload)
        {
            var entity = await _reportsService.UpdateEntityAsync(id, payload);
            return Ok(entity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var entity = await _reportsService.DeleteEntityAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        [Route("module-templates/search")]
        public async Task<IActionResult> SearchModuleTemplatesAsync(
            [FromBody] ModuleTemplatesCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ModuleTemplatesCriteria>(criteria, page, pageSize);
            var approvers = await _reportsService.GetModuleTemplatesAsync(dbRequest);
            return Ok(approvers);
        }
    }
}
