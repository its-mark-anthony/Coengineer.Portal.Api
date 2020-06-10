using System;
using System.Net;
using System.Threading.Tasks;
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
    /// Timesheets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("timesheets")]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.BadRequest)]
    public class TimesheetsController : ApiControllerBase
    {
        private readonly IApiTimesheetService _apiTimesheetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimesheetService">API Timesheets Service</param>
        public TimesheetsController(
            ILogger<TimesheetsController> logger,
            IApiTimesheetService apiTimesheetService)
            : base(logger)
        {
            _apiTimesheetService = apiTimesheetService;
        }

        /// <summary>
        /// Gets the list of timesheets
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _apiTimesheetService.GetTimesheetsAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timesheet details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiTimesheetService.GetTimesheetAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the week range of the timesheet
        /// </summary>
        /// <param name="date">Specific date for the current week covered.</param>
        [HttpGet]
        [Route("week-range/{date}")]
        public async Task<IActionResult> GetWeekRange(string date)
        {
            var timesheets = await _apiTimesheetService.GetTimesheetByDate(date);
            return ApiResponse(timesheets);
        }

        /// <summary>
        /// Saves the timesheet
        /// </summary>
        /// <param name="payload">Payload of the entity to be saved.</param>
        [HttpPost]
        public async Task<IActionResult> SaveAsync([FromBody] TimesheetSaveDto payload)
        {
            var response = await _apiTimesheetService.SaveTimesheetAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Submits the timesheet
        /// </summary>
        /// <param name="id">Entity id to be submitted.</param>
        /// <returns></returns>
        [HttpPost]
        [Route("{id}/submit")]
        public async Task<IActionResult> SubmitAsync(Guid id)
        {
            var response = await _apiTimesheetService.SubmitTimesheetAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Reopens the timesheet
        /// </summary>
        /// <param name="id">Entity id to be re-opened</param>
        /// <param name="comment">Comment of re-opening the timesheet</param>
        [HttpPost]
        [Route("{id}/reopen")]
        public async Task<IActionResult> ReopenAsync(Guid id, string comment)
        {
            var response = await _apiTimesheetService.ReopenTimesheetAsync(id, comment);
            return ApiResponse(response);
        }

        [HttpGet]
        [Route("approvers")]
        public async Task<IActionResult> GetApprovers()
        {
            var response = await _apiTimesheetService.GetTimesheetApprovalPathAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("approval-queue")]
        public async Task<IActionResult> GetApprovalQueue()
        {
            var response = await _apiTimesheetService.GetTimesheetApprovalQueueAsync();
            return Ok(response);
        }
    }
}