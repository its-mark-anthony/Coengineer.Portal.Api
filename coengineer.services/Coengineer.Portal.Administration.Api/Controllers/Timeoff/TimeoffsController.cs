using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Shared;
using System.Net;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Timeoff controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class TimeoffsController : ControllerBase
    { 
        private readonly ITimeoffService _timeoffService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="timeoffService">Timeoff Service</param>
        public TimeoffsController(ITimeoffService timeoffService)
        {
            _timeoffService = timeoffService;
        }

        /// <summary>
        /// Search timeoffs
        /// </summary>
        /// <param name="criteria">Search criteria</param>
        [HttpPost]
        [Route("timeoffs/search")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimeoffsAsync([FromBody] TimeoffsCriteriaDto criteria)
        {
            var response = await _timeoffService.SearchTimeoffsAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Search timeoff ranges
        /// </summary>
        /// <param name="criteria">Search criteria</param>
        [HttpPost]
        [Route("timeoffs/range/search")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchTimeoffRangeAsync([FromBody] TimeoffRangesCriteriaDto criteria)
        {
            var response = await _timeoffService.SearchTimeoffRangesAsync(criteria);
            return Ok(response);
        }

        /// <summary>
        /// Get timeoff range by id
        /// </summary>
        /// <param name="id">Id of the target entity to be obtained.</param>
        [HttpGet]
        [Route("timeoffs/range/{id}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<TimeoffRangeDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> GetTimeoffRangeAsync(Guid id)
        {
            var option = new EntityRetrievalOptionDto { ShowAllByTenant = true };
            var response = await _timeoffService.GetTimeoffRangeAsync(id, option);
            return Ok(response);
        }

        /// <summary>
        /// Gets the list of timeoff ranges by the week
        /// </summary>
        /// <param name="date">Day date of the week</param>
        [HttpGet]
        [Route("timeoffs/week-range/{date}")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffRangeDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffWeekByDateAsync(string date)
        {
            var response = await _timeoffService.GetTimeoffWeekByDateAsync(date);
            return Ok(response);
        }

        /// <summary>
        /// Gets User's Timeoff for Approver's View
        /// </summary>
        /// <param name="userId">Owner ID of the Timeoffs</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timeoffs/week-range/{date}/users/{userId}")]
        [AuthorizePermission(PermissionCode.TimeOffManage)]
        [ProducesResponseType(typeof(Response<List<TimeoffDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffWeekByDateAsync(string date, Guid userId)
        {
            var response = await _timeoffService.GetTimeoffWeekByDateAsync(date, userId);
            return Ok(response);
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
            var response = await _timeoffService.CreateTimeoffRangeAsync(payload);
            return Ok(response);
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
            var response = await _timeoffService.UpdateTimeoffRangeAsync(id, payload);
            return Ok(response);
        }

        /// <summary>
        /// Gets Timeoff Status of users per month
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("timeoffs/status/month")]
        [AuthorizePermission(PermissionCode.TimeOffView)]
        [ProducesResponseType(typeof(Response<List<TimeoffStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTimeoffStatusMonthAsync([FromQuery] TimeoffStatusCriteriaDto criteria)
        {
            var response = await _timeoffService.GetTimeoffStatusMonthAsync(criteria);
            return Ok(response);
        }
    }
}
