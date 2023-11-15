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
    /// Project Client Engagements controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectClientEngagementsController : ApiControllerBase
    {
        private readonly IApiProjectClientEngagementService _apiProjectClientEngagementService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectClientEngagementService">API Project Client Engagement Service</param>
        public ProjectClientEngagementsController(
            IMapper mapper,
            ILogger<ProjectsController> logger,
            IApiProjectClientEngagementService apiProjectClientEngagementService)
            : base(logger, mapper)
        {
            _apiProjectClientEngagementService = apiProjectClientEngagementService;
        }

        /// <summary>
        /// Gets the list of Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{id}/client-purchase-orders")]
        [ProducesResponseType(typeof(Response<List<ProjectClientPurchaseOrderDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientPurchaseOrderAsync(Guid id,
            [FromQuery] ProjectClientPurchaseOrderCriteriaDto criteria)
        {
            var response = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Purchase Orders by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        [HttpGet]
        [Route("projects/{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _apiProjectClientEngagementService.GetClientPurchaseOrderAsync(id, purchaseOrderId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Purchase Orders related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="createPayload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects/{id}/client-purchase-orders")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateClientPurchaseOrderAsync(Guid id,
            [FromBody] ProjectClientPurchaseOrderCreateDto createPayload)
        {
            var response = await _apiProjectClientEngagementService.CreateClientPurchaseOrderAsync(id, createPayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Purchase Order by Id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Client Purchase Order Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Purchase Order.</param>
        [HttpPut]
        [Route("projects/{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            [FromBody] ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            var response = await _apiProjectClientEngagementService.UpdateClientPurchaseOrderAsync(id, purchaseOrderId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the Project Order by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="purchaseOrderId">Purchase Order Id</param>
        [HttpDelete]
        [Route("projects/{id}/client-purchase-orders/{purchaseOrderId}")]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientPurchaseOrderDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            var response = await _apiProjectClientEngagementService.DeleteClientPurchaseOrderAsync(id, purchaseOrderId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{id}/client-contracts")]
        [ProducesResponseType(typeof(Response<List<ProjectClientContractDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientContractAsync(
            Guid id,
            [FromQuery] ProjectClientContractCriteriaDto criteria)
        {
            var response = await _apiProjectClientEngagementService.GetClientContractAsync(id, criteria);
            return ApiResponse(response);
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
        public async Task<IActionResult> GetProjectClientContractAsync(Guid id, Guid contractId)
        {
            var response = await _apiProjectClientEngagementService.GetClientContractAsync(id, contractId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates Contracts related to the project
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects/{id}/client-contracts")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateClientContractAsync(Guid id, [FromBody] ProjectClientContractCreateDto payload)
        {
            var response = await _apiProjectClientEngagementService.CreateClientContractAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Contracts by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Client Contract Id</param>
        /// <param name="updatePayload">Payload to update the Project Client Contract.</param>
        [HttpPut]
        [Route("projects/{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectContractAsync(
            Guid id,
            Guid contractId,
            [FromBody] ProjectClientContractUpdateDto updatePayload)
        {
            var response = await _apiProjectClientEngagementService.UpdateClientContractAsync(id, contractId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the Project Budget by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="contractId">Contract Id</param>
        [HttpDelete]
        [Route("projects/{id}/client-contracts/{contractId}")]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectClientContractDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectContractAsync(Guid id, Guid contractId)
        {
            var response = await _apiProjectClientEngagementService.DeleteClientContractAsync(id, contractId);
            return ApiResponse(response);
        }
    }
}