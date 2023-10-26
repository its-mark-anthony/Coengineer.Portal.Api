using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Portal Lookup Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _lookupService;

        public LookupController(
            ILookupService lookupService
            )
        {
            _lookupService = lookupService;
        }

        [HttpGet]
        [Route("lookup/approval-paths")]
        public async Task<IActionResult> GetApprovalPathsAsync()
        {
            var response = await _lookupService.GetApprovalPathsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/companies")]
        public async Task<IActionResult> GetCompanyAsync()
        {
            var response = await _lookupService.GetCompanyAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/client-contracts/{projectId}")]
        public async Task<IActionResult> GetProjectClientContractsAsync(Guid projectId)
        {
            var response = await _lookupService.GetContractsAsync(projectId);
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/departments")]
        public async Task<IActionResult> GetDepartmentAsync()
        {
            var response = await _lookupService.GetDepartmentAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/positions")]
        public async Task<IActionResult> GetPositionsAsync()
        {
            var response = await _lookupService.GetPositionsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/project-budgets/{projectId}")]
        public async Task<IActionResult> GetProjectBudgetsAsync(Guid projectId)
        {
            var response = await _lookupService.GetProjectBudgetsAsync(projectId);
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/projects")]
        public async Task<IActionResult> GetProjectsAsync()
        {
            var response = await _lookupService.GetProjectsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/project-tasks/{projectId}")]
        public async Task<IActionResult> GetProjectTasksAsync(Guid projectId)
        {
            var response = await _lookupService.GetProjectTasksAsync(projectId);
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/client-purchase-orders/{projectId}")]
        public async Task<IActionResult> GetProjectClientPurchaseOrdersAsync(Guid projectId)
        {
            var response = await _lookupService.GetPurchaseOrdersAsync(projectId);
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/users")]
        public async Task<IActionResult> GetUsersAsync()
        {
            var response = await _lookupService.GetUsersAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/contacts")]
        public async Task<IActionResult> GetContactsAsync([FromQuery] ContactCriteriaDto criteria)
        {
            var response = await _lookupService.GetContactsAsync(criteria);
            return Ok(response);
        }

        [HttpGet]
        [Route("lookup/vendors")]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => Ok(await _lookupService.GetVendorsAsync(criteria));

        [HttpGet]
        [Route("lookup/companies/{id}/projects")]
        public async Task<IActionResult> GetCompanyProjectsAsync(Guid id)
            => Ok(await _lookupService.GetCompanyProjectsAsync(id));
    }
}
