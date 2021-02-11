using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Company controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteCompanies)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class CompaniesController : ApiControllerBase
    {
        private readonly IApiCompanyService _apiCompanyService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiCompanyService">API Project Manager Service</param>
        public CompaniesController(
            ILogger<CompaniesController> logger,
            IApiCompanyService apiCompanyService)
                : base(logger)
        {
            _apiCompanyService = apiCompanyService;
        }

        /// <summary>
        /// Gets the list of companies
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<CompanyDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<CompaniesCriteria>(query, page, pageSize);
            var response = await _apiCompanyService.GetEntitiesAsync(dbRequest, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the company details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<CompanyDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiCompanyService.GetEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets public holidays base on logged user's timezone
        /// </summary>
        [HttpGet]
        [Route("{id}/holidays")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<HolidayDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPublicHolidays(Guid id)
        {
            var response = await _apiCompanyService.GetHolidaysAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets user's settings
        /// </summary>
        /// <param name="id">User id</param>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [Route("{id}/settings")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<SettingCategoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        public async Task<IActionResult> GetSettingsAsync(
            Guid id,
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<CompanySettingsCriteria>(query, page, pageSize);
            var response = await _apiCompanyService.GetSettingsAsync(id, dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the settings of the specified user
        /// </summary>
        /// <param name="id">ID of the user to update it's setting</param>
        /// <param name="payload">Setting update payload</param>
        /// <returns></returns>
        [HttpPut]
        [Route("{id}/settings")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<SettingCategoryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        public async Task<IActionResult> UpdateSettingsAsync(Guid id, [FromBody] SettingCategoriesUpdateDto payload)
        {
            var response = await _apiCompanyService.UpdateSettingsAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
