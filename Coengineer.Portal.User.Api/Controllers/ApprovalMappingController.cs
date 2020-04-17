using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.User.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.User.Api.Controllers
{
    [ApiController]
    [Route("approval-mappings")]
    public class ApprovalMappingController : ControllerBase
    { 
        private readonly IApprovalMappingService _approvalMappingService;

        public ApprovalMappingController(IApprovalMappingService approvalService)
        {
            _approvalMappingService = approvalService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid entityId)
        {
            var entity = await _approvalMappingService.GetApprovalMappingAsync(entityId);
            return Ok(entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var entities = await _approvalMappingService.GetAllApprovalMappingsAsync();
            return Ok(entities);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var entities = await _approvalMappingService.SearchApprovalMappingsAsync(request);
            return Ok(entities);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalMappingCreateDto createEntity)
        {
            var createdEntity = await _approvalMappingService.CreateApprovalMappingAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalMappingUpdateDto updateEntity)
        {
            var updatedEntity = await _approvalMappingService.UpdateApprovalMappingAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid entityId)
        {
            var deletedEntity = await _approvalMappingService.DeleteApprovalMappingAsync(entityId);
            return Ok(deletedEntity);
        }
    }
}
