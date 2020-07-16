using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("report-templates")]
    public class ReportTemplatesController : ControllerBase
    {
        private readonly IReportTemplateService _reportTemplateService;

        public ReportTemplatesController(IReportTemplateService reportTemplateService)
        {
            _reportTemplateService = reportTemplateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var approvers = await _reportTemplateService.GetEntitiesAsync(dbRequest);
            return Ok(approvers);
        }
    }
}
