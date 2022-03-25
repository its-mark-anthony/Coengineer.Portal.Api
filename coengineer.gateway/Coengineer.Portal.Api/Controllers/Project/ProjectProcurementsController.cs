using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project Procurement controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectProcurementsController : ApiControllerBase
    {
        private readonly IApiProcurementService _apiProcurementService;
        private readonly IApiApprovalService _apiApprovalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProcurementService">API Procurement Service</param>
        /// <param name="apiApprovalService">API Approval Service</param>
        public ProjectProcurementsController(
            IMapper mapper,
            ILogger<ProjectProcurementsController> logger,
            IApiProcurementService apiProcurementService,
            IApiApprovalService apiApprovalService)
            : base(logger, mapper)
        {
            _apiProcurementService = apiProcurementService;
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Gets the list of procurements based on the Project
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="criteria">Search Criteria of Procurement</param>
        [HttpGet]
        [Route("{id}/procurements")]
        [ProducesResponseType(typeof(Response<List<ProcurementSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectProcurementsAsync(
            Guid id,
            [FromQuery] ProcurementsCriteriaDto criteria)
        {
            criteria.EntityId = id;
            criteria.EntityType = EntityType.Project;

            var apiCriteria = mapper.Map<ProcurementsCriteria>(criteria);
            apiCriteria.IncludeDetails = true;
            var response = await _apiProcurementService.GetProcurementsAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Procurement information by id
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the target entity to be updated.</param>
        [HttpGet]
        [Route("{id}/procurements/{procurementId}")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProcurementAsync(
            Guid id,
            Guid procurementId)
        {
            var response = await _apiProcurementService.GetProcurementAsync(procurementId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the Procurement
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/procurements")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateProjectProcurementAsync(
            Guid id,
            [FromBody] ProcurementCreateDto payload)
        {
            payload.EntityId = id;
            payload.EntityType = EntityType.Project;
            var response = await _apiProcurementService.CreateProcurementAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the Procurement by id
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}/procurements/{procurementId}")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectProcurementAsync(
            Guid id,
            Guid procurementId,
            [FromBody] ProcurementUpdateDto payload)
        {
            var response = await _apiProcurementService.UpdateProcurementAsync(procurementId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones the selected Procurement
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the target entity to be updated.</param>
        [HttpPost]
        [Route("{id}/procurements/{procurementId}/clone")]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProcurementDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CloneProcurementAsync(Guid id, Guid procurementId)
        {
            var response = await _apiProcurementService.CloneProcurementAsync(procurementId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Submit the selected Procurement for Approval
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the Procurement.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/{procurementId}/submit")]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> SubmitProcurementAsync(
            Guid id,
            Guid procurementId,
            [FromBody] ApprovalActionRequestDto request)
        {
            request.EntityId = procurementId;
            request.EntityParentId = id;
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Approve the selected Procurement
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the Procurement.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/{procurementId}/approve")]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> ApproveProcurementAsync(
            Guid id,
            Guid procurementId,
            [FromBody] ApprovalActionRequestDto request)
        {
            request.EntityId = procurementId;
            request.EntityParentId = id;
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Reject the selected Procurement
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the Procurement.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/{procurementId}/reject")]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> RejectProcurementAsync(
            Guid id,
            Guid procurementId,
            [FromBody] ApprovalActionRequestDto request)
        {
            request.EntityId = procurementId;
            request.EntityParentId = id;
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }

        /// <summary>
        /// Reopen the selected Procurement
        /// </summary>
        /// <param name="id">Id of the Project.</param>
        /// <param name="procurementId">Id of the Procurement.</param>
        /// <param name="request">Approval action request payload</param>
        [HttpPost]
        [Route("{id}/procurements/{procurementId}/reopen")]
        [ProducesResponseType(typeof(Response<ApprovalHistoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> ReopenProcurementAsync(
            Guid id,
            Guid procurementId,
            [FromBody] ApprovalActionRequestDto request)
        {
            request.EntityId = procurementId;
            request.EntityParentId = id;
            var response = await _apiApprovalService.DispatchApprovalActionAsync(request);
            return ApiResponse(response);
        }
    }
}
