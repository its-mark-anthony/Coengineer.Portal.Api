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
    /// Department controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteDepartments)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class DepartmentsController : ApiControllerBase
    {
        private readonly IApiDepartmentService _apiDepartmentService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiDepartmentService">API Department Service</param>
        public DepartmentsController(
            ILogger<DepartmentsController> logger,
            IApiDepartmentService apiDepartmentService)
                : base(logger)
        {
            _apiDepartmentService = apiDepartmentService;
        }

        /// <summary>
        /// Search the list of departments
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.DepartmentView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<DepartmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] DepartmentsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiDepartmentService.SearchEntitiesAsync(
                criteria, paging, ApiRequester.Admin);
            return ApiResponse(response);
        }
    }
}
