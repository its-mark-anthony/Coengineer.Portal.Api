using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Portal Lookup Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class LookupController : ApiControllerBase
    {
        private readonly IApiLookupService _lookupService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="lookupService">API Portal Lookup Service</param>
        public LookupController(
            IMapper mapper,
            ILogger<LookupController> logger,
            IApiLookupService lookupService)
            : base(logger, mapper)
        {
            _lookupService = lookupService;
        }

        /// <summary>
        /// Gets the list of Approval Paths
        /// </summary>
        [HttpGet]
        [Route("lookup/approval-paths")]
        [ProducesResponseType(typeof(Response<List<ApprovalPathDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetApprovalPathsAsync()
        {
            var response = await _lookupService.GetApprovalPathsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Clients
        /// </summary>
        [HttpGet]
        [Route("lookup/clients")]
        [ProducesResponseType(typeof(Response<List<ClientDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ClientView)]
        public async Task<IActionResult> GetClientsAsync()
        {
            var response = await _lookupService.GetClientsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Client Engagement Contracts
        /// <param name="projectId">The unique id of the project</param>
        /// </summary>
        [HttpGet]
        [Route("lookup/projects/{projectId}/client-contracts")]
        [ProducesResponseType(typeof(Response<List<ProjectClientContractDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientContractsAsync(Guid projectId)
        {
            var response = await _lookupService.GetContractsAsync(projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Departments
        /// </summary>
        [HttpGet]
        [Route("lookup/departments")]
        [ProducesResponseType(typeof(Response<List<DepartmentDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.DepartmentView)]
        public async Task<IActionResult> GetDepartmentAsync()
        {
            var response = await _lookupService.GetDepartmentAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Positions
        /// </summary>
        [HttpGet]
        [Route("lookup/positions")]
        [ProducesResponseType(typeof(Response<List<PositionDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.PositionView)]
        public async Task<IActionResult> GetPositionsAsync()
        {
            var response = await _lookupService.GetPositionsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Project Budgets
        /// <param name="projectId">The unique id of the project</param>
        /// </summary>
        [HttpGet]
        [Route("lookup/projects/{projectId}/budgets")]
        [ProducesResponseType(typeof(Response<List<ProjectBudgetDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectBudgetsAsync(Guid projectId)
        {
            var response = await _lookupService.GetProjectBudgetsAsync(projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Projects
        /// </summary>
        [HttpGet]
        [Route("lookup/projects")]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectsAsync()
        {
            var response = await _lookupService.GetProjectsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Client Engagement Purchase Orders
        /// <param name="projectId">The unique id of the project</param>
        /// </summary>
        [HttpGet]
        [Route("lookup/projects/{projectId}/client-purchase-orders")]
        [ProducesResponseType(typeof(Response<List<ProjectClientPurchaseOrderDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectClientPurchaseOrdersAsync(Guid projectId)
        {
            var response = await _lookupService.GetPurchaseOrdersAsync(projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Project Tasks
        /// <param name="projectId">The unique id of the project</param>
        /// </summary>
        [HttpGet]
        [Route("lookup/projects/{projectId}/tasks")]
        [ProducesResponseType(typeof(Response<List<ProjectTaskDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectTasksAsync(Guid projectId)
        {
            var response = await _lookupService.GetProjectTasksAsync(projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Users
        /// </summary>
        [HttpGet]
        [Route("lookup/users")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetUsersAsync()
        {
            var response = await _lookupService.GetUsersAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Contacts
        /// <param name="criteria">Search Criteria</param>
        /// </summary>
        [HttpGet]
        [Route("lookup/contacts")]
        [ProducesResponseType(typeof(Response<List<ContactDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetContactsAsync([FromQuery] ContactCriteriaDto criteria)
        {
            var response = await _lookupService.GetContactsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of Vendors
        /// </summary>
        [HttpGet]
        [Route("lookup/vendors")]
        [ProducesResponseType(typeof(Response<List<VendorDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> GetVendorsAsync([FromQuery] VendorCriteriaDto criteria)
            => ApiResponse(await _lookupService.GetVendorsAsync(criteria));

        /// <summary>
        /// Gets the list of projects by company id
        /// </summary>
        [HttpGet]
        [Route("lookup/companies/{id}/projects")]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetCompanyProjectsAsync(Guid id)
            => ApiResponse(await _lookupService.GetCompanyProjectsAsync(id));

        /// <summary>
        /// Gets the list of currencies
        /// </summary>
        [HttpGet]
        [Route("lookup/currencies")]
        [ProducesResponseType(typeof(Response<List<CurrencyDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CurrencyView)]
        public async Task<IActionResult> GetCurrenciesAsync()
            => ApiResponse(await _lookupService.GetCurrenciesAsync());

        /// <summary>
        /// Gets the list of Delivery Contacts
        /// </summary>
        [HttpGet]
        [Route("lookup/deliveries")]
        [ProducesResponseType(typeof(Response<List<DeliveryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.VendorView)]
        public async Task<IActionResult> GetDeliveriesAsync([FromQuery] DeliveryCriteriaDto criteria)
            => ApiResponse(await _lookupService.GetDeliveriesAsync(criteria));
    }
}
