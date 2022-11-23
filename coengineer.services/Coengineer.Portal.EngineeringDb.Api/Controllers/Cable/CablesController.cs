using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.EngineeringDb.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class CablesController : ControllerBase
    {
        private readonly ICableService _cablesService;

        public CablesController(
            ICableService cablesService
            )
        {
            _cablesService = cablesService;
        }

        [HttpGet]
        [Route("cables")]
        public async Task<IActionResult> GetCablesAsync([FromQuery] CableCriteriaDto criteria)
        {
            var response = await _cablesService.GetCablesAsync(criteria);
            return Ok(response);
        }
    }
}
