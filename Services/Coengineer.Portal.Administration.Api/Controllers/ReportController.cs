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
    public class ReportController : ControllerBase
    { 
        private readonly IReportsService _reportsService;

        public ReportController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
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
    }
}
