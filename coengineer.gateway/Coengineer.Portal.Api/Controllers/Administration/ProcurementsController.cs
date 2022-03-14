using System;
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
    /// Procurement controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProcurements)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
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
        public async Task<IActionResult> GetProcurementsAsync(
            [FromQuery] ProcurementsCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ProcurementsCriteria>(criteria);
            apiCriteria.IncludeDetails = true;

            var response = await _apiProcurementService.GetProcurementsAsync(apiCriteria);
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
        public async Task<IActionResult> GetProcurementAsync(Guid id)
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
        public async Task<IActionResult> CreateProcurementAsync([FromBody] ProcurementCreateDto payload)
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
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProcurementAsync(
            Guid id,
            [FromBody] ProcurementUpdateDto payload)
        {
            var response = await _apiProcurementService.UpdateProcurementAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones the selected Procurement
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        [HttpPost]
        [Route("{id}/clone")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CloneProcurementAsync(Guid id)
        {
            var response = await _apiProcurementService.CloneProcurementAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Procurement Detail List
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}/items")]
        [ProducesResponseType(typeof(Response<List<ProcurementItemDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetLineItemsAsync(Guid id)
        {
            var response = await _apiProcurementService.GetProcurementItemsAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets specific Procurement Detail Item
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="itemId">Id of the specific item to obtain.</param>
        [HttpGet]
        [Route("{id}/items/{itemId}")]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProcurementItemAsync(
            Guid id,
            Guid itemId)
        {
            var response = await _apiProcurementService.GetProcurementItemAsync(id, itemId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/items")]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateProcurementItemAsync(
            Guid id,
            [FromBody] ProcurementItemCreateDto payload)
        {
            var response = await _apiProcurementService.CreateProcurementItemAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="itemId">Line Item Id of the Procurement Item</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPut]
        [Route("{id}/items/{itemId}")]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProcurementItemAsync(
            Guid id,
            Guid itemId,
            [FromBody] ProcurementItemUpdateDto payload)
        {
            var response = await _apiProcurementService.UpdateProcurementItemAsync(id, itemId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes a Procurement Line Item
        /// </summary>
        /// <param name="id">Id of the Procurement</param>
        /// <param name="itemId">Line Item Id of the Procurement Item</param>
        [HttpDelete]
        [Route("{id}/items/{itemId}")]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementItemDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProcurementItemAsync(
            Guid id,
            Guid itemId)
        {
            var response = await _apiProcurementService.DeleteProcurementItemAsync(id, itemId);
            return ApiResponse(response);
        }
    }
}
