using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var approvers = await _approvalPathService.GetAllApprovalPathsAsync(dbRequest);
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
    }
}
