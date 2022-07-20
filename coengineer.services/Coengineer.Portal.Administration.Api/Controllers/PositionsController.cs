using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("positions")]
    public class PositionsController : ControllerBase
    { 
        private readonly IPositionService _positionService;

        public PositionsController(IPositionService positionService)
        {
            _positionService = positionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] PositionsCriteriaDto criteria)
        {
            var entities = await _positionService.GetPositionsAsync(criteria);
            return Ok(entities);
        }
    }
}
