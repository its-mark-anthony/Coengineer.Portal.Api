using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    public class ClientEngagementsController : ControllerBase
    {
        private readonly IClientEngagementService _clientEngagementService;

        public ClientEngagementsController(
            IClientEngagementService clientEngagementService)
        {
            _clientEngagementService = clientEngagementService;
        }

        [HttpGet]
        [Route("{id}/client-purchase-order")]
        public async Task<IActionResult> GetClientPurchaseOrderAsync(
            Guid id,
            [FromQuery] ProjectClientPurchaseOrderCriteriaDto criteria)
        {
            criteria.ProjectId = id;
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> GetClientPurchaseOrdersAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.GetClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/client-purchase-order")]
        public async Task<IActionResult> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientPurchaseOrderAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientPurchaseOrderAsync(
                id, purchaseOrderId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/client-purchase-order/{purchaseOrderId}")]
        public async Task<IActionResult> DeleteClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            var response = await _clientEngagementService.DeleteClientPurchaseOrderAsync(id, purchaseOrderId);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-contract")]
        public async Task<IActionResult> GetClientContractAsync(
            Guid id,
            [FromQuery] ProjectClientContractCriteriaDto criteria)
        {
            criteria.ProjectId = id;
            var response = await _clientEngagementService.GetClientContractAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/client-contracts/{contractId}")]
        public async Task<IActionResult> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            var response = await _clientEngagementService.GetClientContractAsync(id, contractId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/client-contract")]
        public async Task<IActionResult> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload)
        {
            var response = await _clientEngagementService.CreateClientContractAsync(id, createPayload);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}/client-contract/{contractId}")]
        public async Task<IActionResult> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload)
        {
            var response = await _clientEngagementService.UpdateClientContractAsync(
                id, contractId, updatePayload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}/client-contract/{contractId}")]
        public async Task<IActionResult> DeleteClientContractAsync(
            Guid id,
            Guid contractId)
        {
            var response = await _clientEngagementService.DeleteClientContractAsync(id, contractId);
            return Ok(response);
        }
    }
}
