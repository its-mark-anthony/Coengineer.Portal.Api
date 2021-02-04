using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("global-settings")]
    public class GeneralSettingsController : ControllerBase
    { 
        private readonly IGlobalSettingsService _globalSettingsService;

        public GeneralSettingsController(IGlobalSettingsService globalSettingsService)
        {
            _globalSettingsService = globalSettingsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<GeneralSettingsCriteria>(query, page, pageSize);
            var globalSettings = await _globalSettingsService.GetEntitiesAsync(dbRequest);
            return Ok(globalSettings);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var globalSetting = await _globalSettingsService.GetEntityAsync(id);
            return Ok(globalSetting);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] GeneralSettingsCreateDto createEntity)
        {
            var createdEntity = await _globalSettingsService.CreateEntityAsync(createEntity);
            return Ok(createdEntity);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] GeneralSettingsUpdateDto updateEntity)
        {
            var updatedEntity = await _globalSettingsService.UpdateEntityAsync(id, updateEntity);
            return Ok(updatedEntity);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var deletedEntity = await _globalSettingsService.DeleteEntityAsync(id);
            return Ok(deletedEntity);
        }

        [HttpGet]
        [Route("calendar/holidays")]
        public async Task<IActionResult> GetHolidaysAsync()
        {
            var response = await _globalSettingsService.GetHolidaysAsync();
            return Ok(response);
        }
    }
}
