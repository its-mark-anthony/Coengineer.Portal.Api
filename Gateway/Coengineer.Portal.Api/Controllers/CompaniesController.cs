using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Company controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteCompanies)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class CompaniesController : ApiControllerBase
    {
        private readonly IApiCompanyService _apiCompanyService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiCompanyService">API Project Manager Service</param>
        public CompaniesController(
            IMapper mapper,
            ILogger<CompaniesController> logger,
            IApiCompanyService apiCompanyService)
                : base(logger, mapper)
        {
            _apiCompanyService = apiCompanyService;
        }

        /// <summary>
        /// Search the list of companies
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<List<CompanyDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] CompaniesCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<CompaniesCriteria>(criteria);
            var response = await _apiCompanyService.SearchCompaniesAsync(apiCriteria, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the company details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<CompanyDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiCompanyService.GetCompanyAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets public holidays base on logged user's timezone
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}/holidays")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(Response<List<HolidayDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPublicHolidays(Guid id)
        {
            var response = await _apiCompanyService.GetHolidaysAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search user's settings
        /// </summary>
        [HttpGet]
        [Route("settings")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserView)]
        public async Task<IActionResult> GetSettingsAsync()
        {
            var response = await _apiCompanyService.GetSettingsAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the settings of the specified user
        /// </summary>
        /// <param name="settingId">Setting ID to update</param>
        /// <param name="payload">Setting update payload</param>
        [HttpPut]
        [Route("settings/{settingId}")]
        [ProducesResponseType(typeof(Response<List<SettingCategoryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.UserEdit)]
        public async Task<IActionResult> UpdateSettingsAsync(Guid settingId, [FromBody] SettingUpdateDto payload)
        {
            var response = await _apiCompanyService.UpdateSettingsAsync(settingId, payload);
            return ApiResponse(response);
        }
    }
}
