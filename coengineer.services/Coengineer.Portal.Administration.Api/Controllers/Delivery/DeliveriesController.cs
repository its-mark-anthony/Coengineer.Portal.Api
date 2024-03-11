using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Delivery controller class
    /// </summary>
    /// <param name="deliveryService">Deliveries Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DeliveriesController(IDeliveryService deliveryService) : ControllerBase
    { 
        private readonly IDeliveryService deliveryService = deliveryService;

        /// <summary>
        /// Get the list of delivery contact
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("deliveries")]
        [AuthorizePermission(PermissionCode.DeliveryView)]
        [ProducesResponseType(typeof(Response<List<DeliveryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetDeliveriesAsync([FromQuery] DeliveryCriteriaDto criteria)
            => Ok(await deliveryService.GetDeliveriesAsync(criteria));

        /// <summary>
        /// Gets the delivery contact details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("deliveries/{id}")]
        [AuthorizePermission(PermissionCode.DeliveryView)]
        [ProducesResponseType(typeof(Response<DeliveryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetDeliveryAsync(Guid id)
            => Ok(await deliveryService.GetDeliveryAsync(id));

        [HttpPatch]
        [Route("deliveries/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.DeliveryEdit)]
        public async Task<IActionResult> PatchDeliveryAsync(Guid id, [FromBody] DeliveryPatchDto payload)
            => Ok(await deliveryService.PatchDeliveryAsync(id, payload));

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
            => Ok(await deliveryService.CreateDeliveryAsync(payload));
    }
}
