using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Delivery controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DeliveriesController : ApiControllerBase
    {
        private readonly IApiDeliveryService _apiDeliveryService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiDeliveryService">API Deliveries Service</param>
        public DeliveriesController(
            IMapper mapper,
            ILogger<DeliveriesController> logger,
            IApiDeliveryService apiDeliveryService)
                : base(logger, mapper)
        {
            _apiDeliveryService = apiDeliveryService;
        }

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
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] DeliveryPatchDto payload)
        {
            var response = await _apiDeliveryService.PatchDeliveryAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
