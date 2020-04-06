using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Approver.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Approver.Api.Controllers
{
    [ApiController]
    [Route("approval-path")]
    public class ApprovalPathsController : ControllerBase
    { 
        private readonly IApprovalPathService _approvalPathService;

        public ApprovalPathsController(IApprovalPathService approvalService)
        {
            _approvalPathService = approvalService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid entityId)
        {
            var entity = await _approvalPathService.GetApprovalPath(entityId);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var entities = await _approvalPathService.GetApprovalPaths(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApprovalPathCreateDto createEntity)
        {
            var createdEntity = await _approvalPathService.CreateApprovalPath(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ApprovalPathUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalPathService.UpdateApprovalPath(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid entityId)
        {
            var deletedEntity = await _approvalPathService.DeleteApprovalPath(entityId);
            return Ok(deletedEntity);
        }
    }
}
