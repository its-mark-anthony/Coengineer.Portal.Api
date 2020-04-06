using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Approver.Service;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Approver.Api.Controllers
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
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid entityId)
        {
            var entity = await _approverService.GetApprover(entityId);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromBody] DbRequest request)
        {
            var entities = await _approverService.GetApprovers(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApproverCreateDto createEntity)
        {
            var createdEntity = await _approverService.CreateApprover(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ApproverUpdateDto updateEntity)
        {
            var updatedEntity = await _approverService.UpdateApprover(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid entityId)
        {
            var deletedEntity = await _approverService.DeleteApprover(entityId);
            return Ok(deletedEntity);
        }
    }
}
