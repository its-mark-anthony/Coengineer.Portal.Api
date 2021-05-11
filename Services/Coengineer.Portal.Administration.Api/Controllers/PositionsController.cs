using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] PositionsCriteria criteria)
        {
            var request = new Request<PositionsCriteria>(criteria);
            var entities = await _positionService.GetPositionsAsync(request);
            return Ok(entities);
        }
    }
}
