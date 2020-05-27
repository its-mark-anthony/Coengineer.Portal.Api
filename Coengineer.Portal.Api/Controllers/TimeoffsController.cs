using System;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("timeoffs")]
    public class TimeoffsController : ControllerBase
    {
        private readonly IApiTimeoffService _apiTimeoffService;

        public TimeoffsController(IApiTimeoffService apiTimeoffService)
        {
            _apiTimeoffService = apiTimeoffService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _apiTimeoffService.GetTimeoffsAsync(dbRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiTimeoffService.GetTimeoffAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TimeoffCreateDto dto)
        {
            var response = await _apiTimeoffService.CreateTimeoffAsync(dto);
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TimeoffUpdateDto dto)
        {
            var response = await _apiTimeoffService.UpdateTimeoffAsync(id, dto);
            return Ok(response);
        }

        [HttpPost]
        [Route("cancel/{id}")]
        public async Task<IActionResult> CancelAsync(Guid id)
        {
            var response = await _apiTimeoffService.CancelTimeoffAsync(id);
            return Ok(response);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiTimeoffService.DeleteTimeoffAsync(id);
            return Ok(response);
        }
    }
}
