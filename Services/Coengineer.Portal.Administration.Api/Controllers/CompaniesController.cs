using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] CompaniesCriteria criteria)
        {
            var request = new Request<CompaniesCriteria>(criteria);
            var entities = await _companyService.GetCompaniesAsync(request);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _companyService.GetCompanyAsync(id);
            return Ok(entity);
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
