using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Auth = Coengineer.Portal.Core.Authentication;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Clients controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ClientsController : ApiControllerBase
    {
        private readonly IApiClientService apiClientService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiClientService">API Clients Service</param>
        public ClientsController(
            IMapper mapper,
            ILogger<ClientsController> logger,
            IApiClientService apiClientService)
                : base(logger, mapper)
        {
           this.apiClientService = apiClientService;
        }

        /// <summary>
        /// Get the list of clients
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("clients")]
        [ProducesResponseType(typeof(Response<List<ClientDto>>), (int)HttpStatusCode.OK)]
        [Auth.AuthorizePermission(PermissionCode.ClientView)]
        public async Task<IActionResult> GetClientsAsync([FromQuery] ClientsCriteriaDto criteria)
            => ApiResponse(await apiClientService.GetClientsAsync(criteria));

        /// <summary>
        /// Gets the client details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("clients/{id}")]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.OK)]
        [Auth.AuthorizePermission(PermissionCode.ClientView)]
        public async Task<IActionResult> GetClientAsync(Guid id)
            => ApiResponse(await apiClientService.GetClientAsync(id));

        /// <summary>
        /// Creates the client
        /// </summary>
        /// <param name="payload">Payload to create the entity.</param>
        [HttpPost]
        [Route("clients")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [Auth.AuthorizePermission(PermissionCode.ClientEdit)]
        public async Task<IActionResult> CreateClientAsync([FromBody] ClientCreateDto payload)
            => ApiResponse(await apiClientService.CreateClientAsync(payload));

        /// <summary>
        /// Updates the client by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("clients/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [Auth.AuthorizePermission(PermissionCode.ClientEdit)]
        public async Task<IActionResult> UpdateClientAsync(Guid id, [FromBody] ClientUpdateDto payload)
            => ApiResponse(await apiClientService.UpdateClientAsync(id, payload));

        /// <summary>
        /// Deletes the client by Id
        /// </summary>
        /// <param name="id">Id of the entity to delete.</param>
        [HttpDelete]
        [Route("clients/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [Auth.AuthorizePermission(PermissionCode.ClientEdit)]
        public async Task<IActionResult> DeleteClientAsync(Guid id)
            => ApiResponse(await apiClientService.DeleteClientAsync(id));
    }
}
