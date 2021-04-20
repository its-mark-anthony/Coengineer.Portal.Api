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
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteModules)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class ModulesController : ApiControllerBase
    {
        private readonly IApiModuleService _apiModuleService;

        public ModulesController(
            ILogger<ModulesController> logger,
            IApiModuleService apiModuleService)
            : base(logger)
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
        [ProducesResponseType(typeof(ServiceCollectionResponse<ModuleDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ModulesCriteria criteria)
        {
            var response = await _apiModuleService.SearchEntitiesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
