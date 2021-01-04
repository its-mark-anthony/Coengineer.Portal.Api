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
        /// Gets the list of modules
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.ReportView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ModuleDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<ModulesCriteria>(query, page, pageSize);
            var response = await _apiModuleService.GetEntitiesAsync(dbRequest);
            return ApiResponse(response);
        }
    }
}
