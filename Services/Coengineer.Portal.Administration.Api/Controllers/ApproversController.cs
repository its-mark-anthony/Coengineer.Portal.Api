using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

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

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ApproversCriteria criteria)
        {
            var dbRequest = new Request<ApproversCriteria>(criteria);
            var approvers = await _approverService.GetApproversAsync(dbRequest);
            return Ok(approvers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _approverService.GetApproverAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ApproverCreateDto createEntity)
        {
            var createdEntity = await _approverService.CreateApproverAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApproverUpdateDto updateEntity)
        {
            var updatedEntity = await _approverService.UpdateApproverAsync(id, updateEntity);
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
