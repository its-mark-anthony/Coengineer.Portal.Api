using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] RolesCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<RolesCriteria>(criteria, page, pageSize);
            var entities = await _roleService.GetEntitiesAsync(dbRequest);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _roleService.GetEntityAsync(id);
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] RoleCreateDto createEntity)
        {
            var createdEntity = await _roleService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] RoleUpdateDto updateEntity)
        {
            var updatedEntity = await _roleService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _roleService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpPost]
        [Route("{id}/permissions/search")]
        public async Task<IActionResult> SearchRolePermissionsAsync(
            [FromBody] RolePermissionsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<RolePermissionsCriteria>(criteria, page, pageSize);
            var entities = await _roleService.GetRolePermissionsAsync(id, dbRequest);
            return Ok(entities);
        }
    }
}
