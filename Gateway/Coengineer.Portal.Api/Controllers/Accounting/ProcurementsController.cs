using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Procurement controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProcurements)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ProcurementsController : ApiControllerBase
    {
        private readonly IApiProcurementService _apiProcurementService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProcurementService">API Procurement Service</param>
        public ProcurementsController(
            IMapper mapper,
            ILogger<ProcurementsController> logger,
            IApiProcurementService apiProcurementService)
            : base(logger, mapper)
        {
            _apiProcurementService = apiProcurementService;
        }

        /// <summary>
        /// Gets the list of approval paths
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [ProducesResponseType(typeof(Response<List<ProcurementSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ProcurementsCriteriaDto criteria)
        {
            var response = await _apiProcurementService.GetAllProcurementAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Procurement information by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProcurementService.GetProcurementAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Procurement
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ProcurementCreateDto payload)
        {
            var response = await _apiProcurementService.CreateProcurementAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Procurement by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProcurementUpdateDto payload)
        {
            var response = await _apiProcurementService.UpdateProcurementAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
