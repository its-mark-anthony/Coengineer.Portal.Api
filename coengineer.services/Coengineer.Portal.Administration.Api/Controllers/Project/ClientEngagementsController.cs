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
    /// Project Client Engagements controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ClientEngagementsController : ControllerBase
    {
        private readonly IClientEngagementService _clientEngagementService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="clientEngagementService">Project Clieng Engagement Service</param>
        public ClientEngagementsController(IClientEngagementService clientEngagementService)
        {
            _clientEngagementService = clientEngagementService;
        }

        /// <summary>
        /// Gets the list of Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{id}/client-purchase-order")]
        [ProducesResponseType(typeof(Response<List<ProjectClientPurchaseOrderDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetClientPurchaseOrderAsync(Guid id, [FromQuery] ProjectClientPurchaseOrderCriteriaDto criteria)
        {
            criteria.ProjectId = id;
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Gets the Purchase Orders by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        [HttpGet]
        [Route("projects/{id}/client-purchase-order/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetClientPurchaseOrdersAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        /// <summary>
        /// Creates Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="createPayload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects/{id}/client-purchase-order")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateClientPurchaseOrderAsync(Guid id, [FromBody] ProjectClientPurchaseOrderCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientPurchaseOrderAsync(id, createPayload);
            return Ok(response);
        }

        /// <summary>
        /// Updates the Purchase Order by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Purchase Order.</param>
        [HttpPut]
        [Route("projects/{id}/client-purchase-order/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            [FromBody] ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientPurchaseOrderAsync(
                id, purchaseOrderId, updatePayload);
            return Ok(response);
        }

        /// <summary>
        /// Deletes the Project Order by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Purchase Order Id</param>
        [HttpDelete]
        [Route("projects/{id}/client-purchase-order/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.DeleteClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{id}/client-contract")]
        [ProducesResponseType(typeof(Response<List<ProjectClientContractDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetClientContractAsync(Guid id, [FromQuery] ProjectClientContractCriteriaDto criteria)
        {
            criteria.ProjectId = id;
            var response = await _clientEngagementService.GetClientContractAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Gets the  Contract by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Client Contract Id</param>
        [HttpGet]
        [Route("projects/{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetClientContractAsync(Guid id, Guid contractId)
        {
            var response = await _clientEngagementService.GetClientContractAsync(id, contractId);
            return Ok(response);
        }

        /// <summary>
        /// Creates Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects/{id}/client-contract")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateClientContractAsync(Guid id, [FromBody] ProjectClientContractCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientContractAsync(id, createPayload);
            return Ok(response);
        }

        /// <summary>
        /// Updates the Contracts by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Client Contract Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Contract.</param>
        [HttpPut]
        [Route("projects/{id}/client-contract/{contractId}")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            [FromBody] ProjectClientContractUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientContractAsync(
                id, contractId, updatePayload);
            return Ok(response);
        }

        /// <summary>
        /// Deletes the Project Budget by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Contract Id</param>
        [HttpDelete]
        [Route("projects/{id}/client-contract/{contractId}")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteClientContractAsync(Guid id, Guid contractId)
        {
            var response = await _clientEngagementService.DeleteClientContractAsync(id, contractId);
            return Ok(response);
        }
    }
}
