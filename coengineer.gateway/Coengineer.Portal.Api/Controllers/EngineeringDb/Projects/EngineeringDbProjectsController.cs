using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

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
        /// Gets the list of EngineeringDb Projects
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

        /// <summary>
        /// Gets the EngineeringDb Projects by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("engineeringdb/projects/{id}")]
        [ProducesResponseType(typeof(Response<EngineeringDbProjectDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectView)]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var response = await _apiEngineeringDbProjectService.GetProjectAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the EngineeringDb Project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("engineeringdb/projects")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] EngineeringDbProjectCreateDto payload)
        {
            var response = await _apiEngineeringDbProjectService.CreateProjectAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the EngineeringDb Project
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPut]
        [Route("engineeringdb/projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectEdit)]
        public async Task<IActionResult> PutAsync(
            Guid id,
            [FromBody] EngineeringDbProjectUpdateDto payload)
        {
            var response = await _apiEngineeringDbProjectService.UpdateProjectAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Patches the EngineeringDb Project
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPatch]
        [Route("engineeringdb/projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectEdit)]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] EngineeringDbProjectPatchDto payload)
        {
            var response = await _apiEngineeringDbProjectService.PatchProjectAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the EngineeringDb Project
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        [HttpDelete]
        [Route("engineeringdb/projects/{id}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.EngineeringDbProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiEngineeringDbProjectService.DeleteProjectAsync(id);
            return ApiResponse(response);
        }
    }
}