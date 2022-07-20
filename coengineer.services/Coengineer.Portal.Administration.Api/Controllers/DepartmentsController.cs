using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("departments")]
    public class DepartmentsController : ControllerBase
    { 
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] DepartmentsCriteriaDto criteria)
        {
            var entities = await _departmentService.GetDepartmentsAsync(criteria);
            return Ok(entities);
        }
    }
}
