using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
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
    /// <summary>
    /// Department controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DepartmentsController : ApiControllerBase
    {
        private readonly IApiDepartmentService _apiDepartmentService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiDepartmentService">API Department Service</param>
        public DepartmentsController(
            IMapper mapper,
            ILogger<DepartmentsController> logger,
            IApiDepartmentService apiDepartmentService)
                : base(logger, mapper)
        {
            _apiDepartmentService = apiDepartmentService;
        }

        /// <summary>
        /// Get the list of departments
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("departments")]
        [AuthorizePermission(PermissionCode.DepartmentView)]
        [ProducesResponseType(typeof(Response<List<DepartmentDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] DepartmentsCriteriaDto criteria)
        {
            var response = await _apiDepartmentService.GetAllAsync(criteria, ApiRequester.Admin);
            return ApiResponse(response);
        }
    }
}
