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
    /// Clients controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ClientsController : ControllerBase
    { 
        private readonly IClientService clientService;

        public ClientsController(IClientService clientService)
        { 
            this.clientService = clientService;
        }

        [HttpGet]
        [Route("clients")]
        [AuthorizePermission(PermissionCode.ClientView)]
        [ProducesResponseType(typeof(Response<List<ClientDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetClientsAsync([FromQuery] ClientsCriteriaDto criteria)
            => Ok(await clientService.GetClientsAsync(criteria));

        [HttpGet]
        [Route("clients/{id}")]
        [AuthorizePermission(PermissionCode.ClientView)]
        [ProducesResponseType(typeof(Response<List<ClientDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetClientAsync(Guid id)
            => Ok(await clientService.GetClientAsync(id));

        [HttpPost]
        [Route("clients")]
        [AuthorizePermission(PermissionCode.ClientEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> CreateAsync([FromBody] ClientCreateDto createPayload)
            => Ok(await clientService.CreateClientAsync(createPayload));

        [HttpPut]
        [Route("clients/{id}")]
        [AuthorizePermission(PermissionCode.ClientEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ClientUpdateDto updatePayload)
            => Ok(await clientService.UpdateClientAsync(id, updatePayload));

        [HttpDelete]
        [Route("clients/{id}")]
        [AuthorizePermission(PermissionCode.ClientEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
            => Ok(await clientService.DeleteClientAsync(id));
    }
}
