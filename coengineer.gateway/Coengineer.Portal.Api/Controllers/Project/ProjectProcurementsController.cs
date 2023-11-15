using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project Procurement controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectProcurementsController : ApiControllerBase
    {
        private readonly IApiProcurementService _apiProcurementService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProcurementService">API Procurement Service</param>
        public ProjectProcurementsController(
            IMapper mapper,
            ILogger<ProjectProcurementsController> logger,
            IApiProcurementService apiProcurementService)
            : base(logger, mapper)
        {
            _apiProcurementService = apiProcurementService;
        }

        /// <summary>
        /// Gets the list of procurements
        /// </summary>
        /// <param name="criteria">Search Criteria of Procurement</param>
        [HttpGet]
        [Route("projects/procurements")]
        [ProducesResponseType(typeof(Response<List<ProcurementDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProcurementView)]
        public async Task<IActionResult> GetProjectProcurementsAsync([FromQuery] ProcurementsCriteriaDto criteria)
        {
            criteria.EntityType = EntityType.Project;

            var response = await _apiProcurementService.GetProcurementsAsync(criteria);
            return ApiResponse(response);
        }
    }
}
