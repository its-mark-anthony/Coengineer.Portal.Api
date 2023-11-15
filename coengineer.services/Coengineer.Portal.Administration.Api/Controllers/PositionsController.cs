using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Position controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class PositionsController : ControllerBase
    { 
        private readonly IPositionService _positionService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="positionService">Position Service</param>
        public PositionsController(IPositionService positionService)
        {
            _positionService = positionService;
        }

        /// <summary>
        /// Get the list of positions
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("positions")]
        [AuthorizePermission(PermissionCode.PositionView)]
        [ProducesResponseType(typeof(Response<List<PositionDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync([FromQuery] PositionsCriteriaDto criteria)
        {
            var entities = await _positionService.GetPositionsAsync(criteria);
            return Ok(entities);
        }
    }
}
