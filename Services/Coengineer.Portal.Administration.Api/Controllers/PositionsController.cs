using System.Threading.Tasks;
using Coengineer.Portal.Core;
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
            [FromBody] PositionsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<PositionsCriteria>(criteria, page, pageSize);
            var entities = await _positionService.GetEntitiesAsync(request);
            return Ok(entities);
        }
    }
}
