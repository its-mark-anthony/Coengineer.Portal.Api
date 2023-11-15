using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Company controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class CompaniesController : ControllerBase
    { 
        private readonly ICompanyService _companyService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="companyService">Company Service</param>
        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        /// <summary>
        /// Gets public holidays base on logged user's timezone
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("companies/{id}/holidays")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<List<HolidayDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetHolidaysAsync(Guid id)
        {
            var response = await _companyService.GetHolidaysAsync(id);
            return Ok(response);
        }

        /// <summary>
        /// Get user's settings
        /// </summary>
        [HttpGet]
        [Route("companies/settings")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CompanyView)]
        public async Task<IActionResult> GetCompanySettingsAsync()
        {
            var entities = await _companyService.GetCompanySettingsAsync();
            return Ok(entities);
        }

        /// <summary>
        /// Updates the settings of the specified user
        /// </summary>
        /// <param name="settingId">Setting ID to update</param>
        /// <param name="payload">Setting update payload</param>
        [HttpPut]
        [Route("companies/settings/{settingId}")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateCompanySettingsAsync(Guid settingId, [FromBody] SettingUpdateDto payload)
        {
            var entities = await _companyService.UpdateCompanySettingsAsync(settingId, payload);
            return Ok(entities);
        }
    }
}
