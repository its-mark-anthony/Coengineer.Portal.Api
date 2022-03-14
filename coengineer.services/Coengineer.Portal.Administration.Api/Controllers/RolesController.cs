using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("roles")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] RolesCriteria criteria)
        {
            var dbRequest = new Request<RolesCriteria>(criteria);
            var entities = await _roleService.GetRolesAsync(dbRequest);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _roleService.GetRoleAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] RoleCreateDto createEntity)
        {
            var createdEntity = await _roleService.CreateRoleAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] RoleUpdateDto updateEntity)
        {
            var updatedEntity = await _roleService.UpdateRoleAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _roleService.DeleteRoleAsync(id);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("{id}/permissions")]
        public async Task<IActionResult> GetAllRolePermissionsAsync(
            Guid id,
            [FromQuery] RolePermissionsCriteria criteria)
        {
            var dbRequest = new Request<RolePermissionsCriteria>(criteria);
            var entities = await _roleService.GetRolePermissionsAsync(id, dbRequest);
            return Ok(entities);
        }
    }
}
