using System;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Api.Controllers
{
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IApiProjectService _apiProjectService;

        public ProjectsController(IApiProjectService apiProjectService)
        {
            _apiProjectService = apiProjectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _apiProjectService.GetProjectsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProjectService.GetProjectAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromBody] DbRequest request)
        {
            var response = await _apiProjectService.SearchProjectsAsync(request);
            return Ok(response);
        }
    }
}
