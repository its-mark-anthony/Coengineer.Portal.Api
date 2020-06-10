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
    /// Timeoff controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("timeoffs")]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceEntityResponse<ErrorBase>), (int)HttpStatusCode.BadRequest)]
    public class TimeoffsController : ApiControllerBase
    {
        private readonly IApiTimeoffService _apiTimeoffService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiTimeoffService">API Timeoff Service</param>
        public TimeoffsController(
            ILogger<TimeoffsController> logger,
            IApiTimeoffService apiTimeoffService)
            : base(logger)
        {
            _apiTimeoffService = apiTimeoffService;
        }

        /// <summary>
        /// Gets the list of timeoffs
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
            var response = await _apiTimeoffService.GetTimeoffsAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the timeoff details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiTimeoffService.GetTimeoffAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the timeoff
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimeoffCreateDto payload)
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
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffUpdateDto payload)
        {
            var response = await _apiTimeoffService.UpdateTimeoffAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Cancel the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be cancelled.</param>
        [HttpPost]
        [Route("cancel/{id}")]
        public async Task<IActionResult> CancelAsync(Guid id)
        {
            var response = await _apiTimeoffService.CancelTimeoffAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the timeoff by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiTimeoffService.DeleteTimeoffAsync(id);
            return ApiResponse(response);
        }

        [HttpGet]
        [Route("approvers")]
        public async Task<IActionResult> GetApproversAsync()
        {
            var response = await _apiTimeoffService.GetTimeoffApprovalPathAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("approval-queue")]
        public async Task<IActionResult> GetApprovalQueue()
        {
            var response = await _apiTimeoffService.GetTimeoffApprovalQueueAsync();
            return Ok(response);
        }
    }
}
