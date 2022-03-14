using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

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
        /// Get the list of modules
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(Response<List<ModuleDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ModulesCriteriaDto criteria)
        {
            var response = await _apiModuleService.GetAllModulesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
