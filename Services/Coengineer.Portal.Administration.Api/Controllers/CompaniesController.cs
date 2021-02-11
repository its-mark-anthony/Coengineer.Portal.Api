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

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<CompaniesCriteria>(query, page, pageSize);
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

        [HttpPost]
        public async Task<IActionResult> CreateCompanyAsync([FromBody] CompanyCreateDto payload)
        {
            var response = await _companyService.CreateEntityAsync(payload);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/holidays")]
        public async Task<IActionResult> GetHolidaysAsync(Guid id)
        {
            var response = await _companyService.GetHolidaysAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("{id}/settings")]
        public async Task<IActionResult> GetCompanySettingsAsync(Guid id,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var request = new DbRequest<CompanySettingsCriteria>(query, page, pageSize);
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
