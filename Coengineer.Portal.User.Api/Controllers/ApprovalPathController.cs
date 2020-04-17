using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.User.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.User.Api.Controllers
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
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid entityId)
        {
            var entity = await _approvalPathService.GetApprovalPathAsync(entityId);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var entities = await _approvalPathService.GetAllApprovalPathsAsync();
            return Ok(entities);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var entities = await _approvalPathService.SearchApprovalPathsAsync(request);
            return Ok(entities);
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
        public async Task<IActionResult> DeleteAsync(Guid entityId)
        {
            var deletedEntity = await _approvalPathService.DeleteApprovalPathAsync(entityId);
            return Ok(deletedEntity);
        }
    }
}
