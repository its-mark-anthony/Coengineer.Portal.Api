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
    /// <param name="companyService">Company Service</param>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class CompaniesController(ICompanyService companyService) : ControllerBase
    { 
        private readonly ICompanyService companyService = companyService;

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
            var response = await companyService.GetHolidaysAsync(id);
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
            var entities = await companyService.GetCompanySettingsAsync();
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
            var entities = await companyService.UpdateCompanySettingsAsync(settingId, payload);
            return Ok(entities);
        }

        #region Company Management
        /// <summary>
        /// Get company theming general settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Company Setting on General</returns>
        [HttpGet]
        [Route("companies/{id}/general")]
        [ProducesResponseType(typeof(Response<CompanySettingGeneralDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CompanyView)]
        public async Task<IActionResult> GetCompanySettingGeneralAsync(Guid id)
            => Ok(await companyService.GetCompanySettingGeneralAsync(id));

        /// <summary>
        /// Patch company general settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Patch payload</param>
        /// <returns>Company Id</returns>
        [HttpPatch]
        [Route("companies/{id}/general")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        public async Task<IActionResult> PatchCompanySettingGeneralAsync(Guid id, [FromBody] CompanySettingGeneralPatchDto payload)
            => Ok(await companyService.PatchCompanySettingGeneralAsync(id, payload));

        /// <summary>
        /// Get company theme settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Company Setting on Theme</returns>
        [HttpGet]
        [Route("companies/{id}/theme")]
        [ProducesResponseType(typeof(Response<CompanySettingThemeDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CompanyView)]
        public async Task<IActionResult> GetCompanySettingThemeAsync(Guid id)
            => Ok(await companyService.GetCompanySettingThemeAsync(id));

        /// <summary>
        /// Patch company theme settings
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Patch payload</param>
        /// <returns>Company Id</returns>
        [HttpPatch]
        [Route("companies/{id}/theme")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        public async Task<IActionResult> PatchCompanySettingThemeAsync(Guid id, [FromBody] CompanySettingThemePatchDto payload)
            => Ok(await companyService.PatchCompanySettingThemeAsync(id, payload));

        #endregion

        #region Company Setting Logo
        /// <summary>
        /// Get the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Attachment data of the company logo</returns>
        [HttpGet]
        [Route("companies/{id}/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<AttachmentDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanySettingLogoAsync(Guid id)
            => Ok(await companyService.GetCompanySettingLogoAsync(id));

        /// <summary>
        /// Create/Save the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Attachment request payload</param>
        /// <returns>Attachment id of the logo uploaded.</returns>
        [HttpPost]
        [Route("companies/{id}/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UploadCompanySettingLogoAsync(Guid id, [FromBody] AttachmentRequestDto payload)
            => Ok(await companyService.UploadCompanySettingLogoAsync(id, payload));

        /// <summary>
        /// Remove the company setting logo
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <returns>Attachment id of the logo removed.</returns>
        [HttpDelete]
        [Route("companies/{id}/logo")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> RemoveCompanySettingLogoAsync(Guid id)
            => Ok(await companyService.RemoveCompanySettingLogoAsync(id));
        #endregion

        #region Company Clients
        /// <summary>
        /// Get company clients
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="criteria">Search criteria.</param>
        /// <returns>List of company clients.</returns>
        [HttpGet]
        [Route("companies/{id}/clients")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<List<ClientDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetCompanyClientsAsync(Guid id, [FromQuery] ClientsCriteriaDto criteria)
            => Ok(await companyService.GetCompanyClientsAsync(id, criteria));

        /// <summary>
        /// Get company client by id
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the client.</param>
        /// <returns>Company client details.</returns>
        [HttpGet]
        [Route("companies/{id}/clients/{clientId}")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetCompanyClientAsync(Guid id, Guid clientId)
            => Ok(await companyService.GetCompanyClientAsync(id, clientId));

        /// <summary>
        /// Create company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="payload">Entity create payload.</param>
        /// <returns>Id of the created entity.</returns>
        [HttpPost]
        [Route("companies/{id}/clients")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateCompanyClientAsync(Guid id, [FromBody] ClientCreateDto payload)
            => Ok(await companyService.CreateCompanyClientAsync(id, payload));

        /// <summary>
        /// Update company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the entity to be updated.</param>
        /// <param name="payload">Entity update payload.</param>
        /// <returns>Id of the created entity.</returns>
        [HttpPut]
        [Route("companies/{id}/clients/{clientId}")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateCompanyClientAsync(Guid id, Guid clientId, [FromBody] ClientUpdateDto payload)
            => Ok(await companyService.UpdateCompanyClientAsync(id, clientId, payload));

        /// <summary>
        /// Delete company client
        /// </summary>
        /// <param name="id">Id of the company.</param>
        /// <param name="clientId">Id of the entity to be deleted.</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("companies/{id}/clients/{clientId}")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> DeleteCompanyClientAsync(Guid id, Guid clientId)
            => Ok(await companyService.DeleteCompanyClientAsync(id, clientId));
        #endregion
    }
}
