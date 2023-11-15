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
    /// Timeoff controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimeoffsController : ApiControllerBase
    {
        private readonly IApiTimeoffService _apiTimeoffService;
        private readonly IUserContext _userContext;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimeoffService">API Timeoff Service</param>
        /// <param name="userContext">API User Context Service</param>
        public TimeoffsController(
            IMapper mapper,
            ILogger<TimeoffsController> logger,

            IApiTimeoffService apiTimeoffService,
            IUserContext userContext)
            : base(logger, mapper)
        {
            _apiTimeoffService = apiTimeoffService;
            _userContext = userContext;
        }

        /// <summary>
        /// Gets the timeoff range by id
        /// </summary>
        /// <param name="id">Id of the entity to obtained.</param>
        [HttpGet]
        [Route("timeoffs/range/{id}")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimeOffManage
        )]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffRangeAsync(Guid id)
        {
            var requester = _userContext.HasPermission(PermissionCode.TimeOffManage)
                ? ApiRequester.Admin : ApiRequester.Secured;
            var response = await _apiTimeoffService.GetTimeoffRangeAsync(id, requester);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of timeoff ranges
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timeoffs/range")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffRangeDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllTimeoffRangesAsync(
            [FromQuery] TimeoffRangesCriteriaDto criteria)
        {
            var response = await _apiTimeoffService.SearchTimeoffRangesAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the list of timeoff ranges by the week
        /// </summary>
        /// <param name="date">Day date of the week</param>
        [HttpGet]
        [Route("timeoffs/week-range/{date}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffRangeDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffByWeekRangeAsync(string date)
        {
            var response = await _apiTimeoffService.GetTimeoffWeekByDateAsync(date);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets User's Timeoff for Approver's View
        /// </summary>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timeoffs/range/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllUserTimeoffRangesAsync(
            Guid userId,
            [FromQuery] TimeoffRangesCriteriaDto criteria)
        {
            criteria.UserId = userId;
            var timeoffs = await _apiTimeoffService.SearchTimeoffRangesAsync(criteria, ApiRequester.Admin);
            return ApiResponse(timeoffs);
        }

        /// <summary>
        /// Gets the list of timeoff ranges by the week of the specified user
        /// </summary>
        /// <param name="date">Day date of the week</param>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        [HttpGet]
        [Route("timeoffs/week-range/{date}/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffRangeDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserTimeoffByWeekRangeAsync(string date, Guid userId)
        {
            var response = await _apiTimeoffService.GetUserTimeoffWeekByDateAsync(date, userId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the timeoff range by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("timeoffs/range/{id}")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateTimeoffRangeAsync(Guid id, [FromBody] TimeoffRangeSaveDto payload)
        {
            var response = await _apiTimeoffService.UpdateTimeoffRangeAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Create Timeoff Range
        /// </summary>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPost]
        [Route("timeoffs/range")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateTimeoffRangeAsync([FromBody] TimeoffRangeSaveDto payload)
        {
            var response = await _apiTimeoffService.CreateTimeoffRangeAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets Timeoff Status of users per month
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timeoffs/status/month")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffStatusMonthAsync(
            [FromQuery] TimeoffStatusCriteriaDto criteria)
        {
            var timeoffs = await _apiTimeoffService.GetTimeoffStatusMonthAsync(criteria);
            return ApiResponse(timeoffs);
        }
    }
}
