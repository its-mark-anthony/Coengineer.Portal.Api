using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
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

        [HttpGet]
        [Route("users/{userId}/modules/{moduleId}")]
        public async Task<IActionResult> GetByUserModuleAsync(Guid userId, Guid moduleId)
        {
            var entities = await _approvalPathService.GetApprovalPathByUserModule(userId, moduleId);
            return Ok(entities);
        }
    }
}
