using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("approvers")]
    public class ApproversController : ControllerBase
    { 
        private readonly IApproverService _approverService;

        public ApproversController(IApproverService approverService)
        {
            _approverService = approverService;
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApproversCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ApproversCriteria>(criteria, page, pageSize);
            var approvers = await _approverService.GetEntitiesAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approverService.GetEntityAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ApproverCreateDto createEntity)
        {
            var createdEntity = await _approverService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApproverUpdateDto updateEntity)
        {
            var updatedEntity = await _approverService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _approverService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("available-users")]
        public async Task<IActionResult> GetAvailableUsersAsync()
        {
            var response = await _approverService.GetAvailableUsersAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("users/{userId}")]
        public async Task<IActionResult> GetApproverByUserAsync(Guid userId)
        {
            var response = await _approverService.GetApproverByUserAsync(userId);
            return Ok(response);
        }
    }
}
