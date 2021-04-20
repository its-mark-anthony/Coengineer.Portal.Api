using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApprovalPathsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalPathsCriteria>(criteria, page, pageSize);
            var approvers = await _approvalPathService.GetEntitiesAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approvalPathService.GetEntityAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalPathCreateDto createEntity)
        {
            var createdEntity = await _approvalPathService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalPathUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalPathService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _approvalPathService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("{id}/items/search")]
        public async Task<IActionResult> SearchApprovalPathItemsAsync(
            [FromBody] ApprovalPathItemsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApprovalPathItemsCriteria>(criteria, page, pageSize);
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

        [HttpGet]
        [Route("summary/{moduleId}")]
        public async Task<IActionResult> GetSummaryByModuleAsync(Guid moduleId)
        {
            var response = await _approvalPathService.GetSummaryByModuleAsync(moduleId);
            return Ok(response);
        }

        [HttpGet]
        [Route("users/{userId}/modules/{moduleId}")]
        public async Task<IActionResult> GetUserApprovalPathAsync(Guid userId, Guid moduleId)
        {
            var response = await _approvalPathService.GetUserApprovalPathAsync(userId, moduleId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/clone")]
        public async Task<IActionResult> CloneApprovalPathAsync(Guid id, [FromBody] ApprovalPathCloneDto payload)
        {
            var response = await _approvalPathService.CloneApprovalPathAsync(id, payload);
            return Ok(response);
        }
    }
}
