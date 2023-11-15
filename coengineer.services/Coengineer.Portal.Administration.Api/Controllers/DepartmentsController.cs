using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Department controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class DepartmentsController : ControllerBase
    { 
        private readonly IDepartmentService _departmentService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="departmentService">Department Service</param>
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Get the list of departments
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("departments")]
        [AuthorizePermission(PermissionCode.DepartmentView)]
        [ProducesResponseType(typeof(Response<List<DepartmentDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync([FromQuery] DepartmentsCriteriaDto criteria)
        {
            var entities = await _departmentService.GetDepartmentsAsync(criteria);
            return Ok(entities);
        }
    }
}
