using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.User.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.User.Api.Controllers
{
    [ApiController]
    [Route("approvers")]
    public class ApproverController : ControllerBase
    { 
        private readonly IApproverService _approverService;

        public ApproverController(IApproverService approverService)
        {
            _approverService = approverService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid entityId)
        {
            var entity = await _approverService.GetApproverAsync(entityId);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSync()
        {
            var entities = await _approverService.GetAllApproversAsync();
            return Ok(entities);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchSync([FromBody] DbRequest request)
        {
            var entities = await _approverService.SearchApproversAsync(request);
            return Ok(entities);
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
        public async Task<IActionResult> DeleteAsync(Guid entityId)
        {
            var deletedEntity = await _approverService.DeleteApproverAsync(entityId);
            return Ok(deletedEntity);
        }
    }
}
