using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [ApiController]
    [Route("companies")]
    public class CompaniesController : ControllerBase
    { 
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet]
        [Route("{id}/holidays")]
        public async Task<IActionResult> GetHolidaysAsync(Guid id)
        {
            var response = await _companyService.GetHolidaysAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("settings")]
        public async Task<IActionResult> GetCompanySettingsAsync()
        {
            var entities = await _companyService.GetCompanySettingsAsync();
            return Ok(entities);
        }

        [HttpPut]
        [Route("settings/{settingId}")]
        public async Task<IActionResult> UpdateCompanySettingsAsync(
            Guid settingId,
            [FromBody] SettingUpdateDto payload)
        {
            var entities = await _companyService.UpdateCompanySettingsAsync(settingId, payload);
            return Ok(entities);
        }
    }
}
