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
            [FromQuery] PositionsCriteria criteria)
        {
            var request = new Request<PositionsCriteria>(criteria);
            var entities = await _positionService.GetPositionsAsync(request);
            return Ok(entities);
        }
    }
}
