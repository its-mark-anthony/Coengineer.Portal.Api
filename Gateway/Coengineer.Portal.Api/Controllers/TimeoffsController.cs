using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Timeoff controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteTimeOffs)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimeoffsController : ApiControllerBase
    {
        private readonly IApiTimeoffService _apiTimeoffService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimeoffService">API Timeoff Service</param>
        public TimeoffsController(
            IMapper mapper,
            ILogger<TimeoffsController> logger,
            IApiTimeoffService apiTimeoffService)
            : base(logger, mapper)
        {
            _apiTimeoffService = apiTimeoffService;
        }

        /// <summary>
        /// Search the list of timeoffs
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimeoffsAsync([FromBody] TimeoffsCriteria criteria)
        {
            var response = await _apiTimeoffService.SearchTimeoffsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search User's Timeoff for Approver's View
        /// </summary>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("users/{userId}/search")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchUserTimeoffsAsync(Guid userId, [FromBody] TimeoffsCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<TimeoffsCriteria>(criteria);
            apiCriteria.UserId = userId;

            var timeoffs = await _apiTimeoffService.SearchTimeoffsAsync(apiCriteria, ApiRequester.Admin);
            return ApiResponse(timeoffs);
        }

        /// <summary>
        /// Gets the timeoff details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimeOffManage
        )]
        [ProducesResponseType(typeof(Response<TimeoffDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffAsync(Guid id)
        {
            var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimeOffManage)
                ? ApiRequester.Admin : ApiRequester.Secured;
            var response = await _apiTimeoffService.GetTimeoffAsync(id, requester);
            return ApiResponse(response);
        }

        /// <summary>
        /// Create timeoff/s base from the dates provided
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateTimeOffRangeAsync([FromBody] TimeoffCreateDto payload)
        {
            var response = await _apiTimeoffService.CreateTimeoffAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<TimeoffDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimeoffDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateTimeoffAsync(Guid id, [FromBody] TimeoffUpdateDto payload)
        {
            var response = await _apiTimeoffService.UpdateTimeoffAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
