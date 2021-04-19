using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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
            [FromBody] CompaniesCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<CompaniesCriteria>(criteria, page, pageSize);
            var entities = await _companyService.GetEntitiesAsync(request);
            return Ok(entities);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            var entity = await _companyService.GetEntityAsync(id);
            return Ok(entity);
        }

        [HttpGet]
        [Route("{id}/holidays")]
        public async Task<IActionResult> GetHolidaysAsync(Guid id)
        {
            var response = await _companyService.GetHolidaysAsync(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("{id}/settings/search")]
        public async Task<IActionResult> GetCompanySettingsAsync(
            [FromBody] CompanySettingsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<CompanySettingsCriteria>(criteria, page, pageSize);
            var entities = await _companyService.GetCompanySettingsAsync(id, request);
            return Ok(entities);
        }

        [HttpPut]
        [Route("{id}/settings")]
        public async Task<IActionResult> UpdateCompanySettingsAsync(
            Guid id,
            [FromBody] SettingCategoriesUpdateDto payload)
        {
            var entities = await _companyService.UpdateCompanySettingsAsync(id, payload);
            return Ok(entities);
        }
    }
}
