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
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteModules)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ModulesController : ApiControllerBase
    {
        private readonly IApiModuleService _apiModuleService;

        public ModulesController(
            IMapper mapper,
            ILogger<ModulesController> logger,
            IApiModuleService apiModuleService)
            : base(logger, mapper)
        {
            _apiModuleService = apiModuleService;
        }

        /// <summary>
        /// Search the list of modules
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ModuleDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ModulesCriteriaDto criteria)
        {
            var response = await _apiModuleService.SearchModulesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
