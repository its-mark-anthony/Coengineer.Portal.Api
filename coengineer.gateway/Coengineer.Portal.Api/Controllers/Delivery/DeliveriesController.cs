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
    /// Delivery controller class
    /// </summary>
    /// <param name="mapper">Data mapper</param>
    /// <param name="logger">Data logger</param>
    /// <param name="apiDeliveryService">API Deliveries Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DeliveriesController(
        IMapper mapper,
        ILogger<DeliveriesController> logger,
        IApiDeliveryService apiDeliveryService) : ApiControllerBase(logger, mapper)
    {
        private readonly IApiDeliveryService apiDeliveryService = apiDeliveryService;

        /// <summary>
        /// Get the list of delivery contacts
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("deliveries")]
        [AuthorizePermission(PermissionCode.DeliveryView)]
        [ProducesResponseType(typeof(Response<List<DeliveryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetDeliveriesAsync([FromQuery] DeliveryCriteriaDto criteria)
            => ApiResponse(await apiDeliveryService.GetDeliveriesAsync(criteria));

        /// <summary>
        /// Gets the delivery contact details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("deliveries/{id}")]
        [AuthorizePermission(PermissionCode.DeliveryView)]
        [ProducesResponseType(typeof(Response<DeliveryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetDeliveryAsync(Guid id)
            => ApiResponse(await apiDeliveryService.GetDeliveryAsync(id));

        /// <summary>
        /// Patches the Delivery by id
        /// </summary>
        /// <param name="id">Id of the target entity to be patched.</param>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPatch]
        [Route("deliveries/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.DeliveryEdit)]
        public async Task<IActionResult> PatchDeliveryAsync(Guid id, [FromBody] DeliveryPatchDto payload)
            => ApiResponse(await apiDeliveryService.PatchDeliveryAsync(id, payload));

        /// <summary>
        /// Create delivery contact
        /// </summary>
        /// <param name="payload">Payload to patched the entity.</param>
        [HttpPost]
        [Route("deliveries")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.DeliveryEdit)]
        public async Task<IActionResult> CreateDeliveryAsync([FromBody] DeliveryCreateDto payload)
            => ApiResponse(await apiDeliveryService.CreateDeliveryAsync(payload));
    }
}
