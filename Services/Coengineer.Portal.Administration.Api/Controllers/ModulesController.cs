using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<ModulesCriteria>(query, page, pageSize);
            var entities = await _moduleService.GetEntitiesAsync(request);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{code}")]
        public async Task<IActionResult> GetByCodeAsync(int code)
        {
            var entity = await _moduleService.GetModuleByCodeAsync((ModuleCode)code);
            return Ok(entity);
        }
    }
}
