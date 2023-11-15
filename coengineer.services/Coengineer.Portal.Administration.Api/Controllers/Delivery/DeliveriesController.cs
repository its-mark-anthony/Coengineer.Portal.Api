using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Delivery controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DeliveriesController : ControllerBase
    { 
        private readonly IDeliveryService _deliveryService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="deliveryService">Deliveries Service</param>
        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
        }

        [HttpPatch]
        [Route("deliveries/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.DeliveryEdit)]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] DeliveryPatchDto payload)
        {
            var response = await _deliveryService.PatchDeliveryAsync(id, payload);
            return Ok(response);
        }
    }
}
