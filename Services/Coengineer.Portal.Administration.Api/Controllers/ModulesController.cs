using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("modules")]
    public class ModulesController : ControllerBase
    { 
        private readonly IModuleService _moduleService;

        public ModulesController(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ModulesCriteria criteria)
        {
            var request = new Request<ModulesCriteria>(criteria);
            var entities = await _moduleService.GetModulesAsync(request);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{code}")]
        public async Task<IActionResult> GetByCodeAsync(int code)
        {
            var entity = await _moduleService.GetModuleByCodeAsync((EntityType)code);
            return Ok(entity);
        }
    }
}
