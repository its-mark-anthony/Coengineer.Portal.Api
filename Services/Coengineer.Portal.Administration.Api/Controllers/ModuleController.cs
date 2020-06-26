using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("modules")]
    public class ModuleController : ControllerBase
    { 
        private readonly IModuleService _moduleService;

        public ModuleController(IModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [HttpGet]
        [Route("{code}")]
        public async Task<IActionResult> GetByCode(int code)
        {
            var entity = await _moduleService.GetModuleByCodeAsync((ModuleCode)code);
            return Ok(entity);
        }

        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _moduleService.GetAllModulesAsync();
            return Ok(entities);
        }
    }
}
