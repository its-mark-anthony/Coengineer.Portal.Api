using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    public class DeliveriesController : ControllerBase
    { 
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
        }

        [HttpPatch]
        [Route("deliveries/{id}")]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] DeliveryPatchDto payload)
        {
            var response = await _deliveryService.PatchDeliveryAsync(id, payload);
            return Ok(response);
        }
    }
}
