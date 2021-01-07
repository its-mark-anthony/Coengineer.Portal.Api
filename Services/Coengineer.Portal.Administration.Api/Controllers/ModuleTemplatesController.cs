using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("module-templates")]
    public class ModuleTemplatesController : ControllerBase
    {
        private readonly IModuleTemplateService _moduleTemplateService;

        public ModuleTemplatesController(IModuleTemplateService moduleTemplateService)
        {
            _moduleTemplateService = moduleTemplateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ModuleTemplatesCriteria>(query, page, pageSize);
            var approvers = await _moduleTemplateService.GetEntitiesAsync(dbRequest);
            return Ok(approvers);
        }
    }
}
