using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Engineering DB (Project) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class EngineeringDbProjectsController : ApiControllerBase
    {
        private readonly IApiEngineeringDbProjectService _apiEngineeringDbProjectService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiEngineeringDbProjectService">API EngineeringDb Project Service</param>
        public EngineeringDbProjectsController(
            IMapper mapper,
            ILogger<EngineeringDbProjectsController> logger,
            IApiEngineeringDbProjectService apiEngineeringDbProjectService)
            : base(logger, mapper)
        {
            _apiEngineeringDbProjectService = apiEngineeringDbProjectService;
        }

        /// <summary>
        /// Gets the list of engindeering db projects
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("engineeringdb/projects")]
        [ProducesResponseType(typeof(Response<List<EngineeringDbProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectView)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] EngineeringDbProjectsCriteriaDto criteria)
        {
            var response = await _apiEngineeringDbProjectService.GetProjectsAsync(criteria);
            return ApiResponse(response);
        }
    }
}
