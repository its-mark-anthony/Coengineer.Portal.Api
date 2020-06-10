using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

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
        [Route("{code}")]
        public async Task<IActionResult> GetByCode(int code)
        {
            var entity = await _moduleService.GetModuleByCodeAsync(code);
            return Ok(entity);
        }
    }
}
