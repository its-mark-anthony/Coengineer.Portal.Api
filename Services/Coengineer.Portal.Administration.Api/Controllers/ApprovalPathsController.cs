using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("approval-paths")]
    public class ApprovalPathsController : ControllerBase
    { 
        private readonly IApprovalPathService _approvalPathService;

        public ApprovalPathsController(IApprovalPathService approvalService)
        {
            _approvalPathService = approvalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ApprovalPathsCriteria criteria)
        {
            var dbRequest = new Request<ApprovalPathsCriteria>(criteria);
            var approvers = await _approvalPathService.GetApprovalPathsAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approvalPathService.GetApprovalPathAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalPathCreateDto createEntity)
        {
            var createdEntity = await _approvalPathService.CreateApprovalPathAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalPathUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalPathService.UpdateApprovalPathAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _approvalPathService.DeleteApprovalPathAsync(id);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/items")]
        public async Task<IActionResult> GetAllApprovalPathItemsAsync(
            Guid id,
            [FromQuery] ApprovalPathItemsCriteria criteria)
        {
            var dbRequest = new Request<ApprovalPathItemsCriteria>(criteria);
            var projects = await _approvalPathService.GetApprovalPathItemsAsync(id, dbRequest);
            return Ok(projects);
        }

        [HttpPost]
        [Route("{id}/items")]
        public async Task<IActionResult> CreateApprovalPathItemAsync(
            Guid id, 
            [FromBody] ApprovalPathItemCreateDto createDto)
        {
            var assignedEntity = await _approvalPathService.CreateApprovalPathItemAsync(id, createDto);
            return Ok(assignedEntity);
        }

        [HttpPut]
        [Route("{id}/items/{itemId}")]
        public async Task<IActionResult> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            [FromBody] ApprovalPathItemUpdateDto updateDto)
        {
            var assignedEntity = await _approvalPathService.UpdateApprovalPathItemAsync(id, itemId, updateDto);
            return Ok(assignedEntity);
        }

        [HttpDelete]
        [Route("{id}/items/{approvalPathItemId}")]
        public async Task<IActionResult> DeleteApprovalPathItemAsync(Guid id, Guid approvalPathItemId)
        {
            var deletedEntity = await _approvalPathService.DeleteApprovalPathItemAsync(id, approvalPathItemId);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("{id}/clone")]
        public async Task<IActionResult> CloneApprovalPathAsync(Guid id, [FromBody] ApprovalPathCloneDto payload)
        {
            var response = await _approvalPathService.CloneApprovalPathAsync(id, payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("details")]
        public async Task<IActionResult> GetApprovalPathByCodeAsync([FromQuery] EntityType moduleCode)
        {
            var response = await _approvalPathService.GetApprovalPathByCodeAsync(moduleCode);
            return Ok(response);
        }

        [HttpGet]
        [Route("entity-approval-paths")]
        public async Task<IActionResult> GetEntityApprovalPathsAsync(
            [FromQuery] EntityModuleApprovalPathsCriteria criteria)
        {
            var dbRequest = new Request<EntityModuleApprovalPathsCriteria>(criteria);
            var response = await _approvalPathService.GetEntityApprovalPathsAsync(dbRequest);
            return Ok(response);
        }

        [HttpPost]
        [Route("entity-approval-paths")]
        public async Task<IActionResult> CreateEntityApprovalPathsAsync(
            [FromBody] EntityModuleApprovalPathCreateDto payload)
        {
            var response = await _approvalPathService.CreateEntityApprovalPathsAsync(payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("entity-approval-paths/{id}")]
        public async Task<IActionResult> UpdateEntityApprovalPathsAsync(
            Guid id,
            [FromBody] EntityModuleApprovalPathUpdateDto payload)
        {
            var response = await _approvalPathService.UpdateEntityApprovalPathsAsync(id, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("entity-approval-paths/{id}")]
        public async Task<IActionResult> DeleteEntityApprovalPathsAsync(Guid id)
        {
            var response = await _approvalPathService.DeleteEntityApprovalPathsAsync(id);
            return Ok(response);
        }
    }
}
