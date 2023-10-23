using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class CompaniesController : ApiControllerBase
    {
        private readonly IMicroserviceSecrets secretsConfig;
        private readonly ICompanyService companyService;

        public CompaniesController(
            ILogger<AccountController> logger,
            IMicroserviceSecrets secretsConfig,
            ICompanyService companyService)
            : base(logger)
        {
            this.secretsConfig = secretsConfig;
            this.companyService = companyService;
        }

        /// <summary>
        /// Gets the list of active companies.
        /// </summary>
        /// <returns>The list of active companies.</returns>
        [HttpGet]
        [Route("companies/active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetActiveCompaniesAsync()
            => ApiResponse(await companyService.GetActiveCompaniesAsync());

        /// <summary>
        /// Gets the list of companies.
        /// </summary>
        /// <param name="filter">The filter for the companies.</param>
        /// <returns>The list of companies.</returns>
        [HttpGet]
        [Route("companies")]
        [AuthorizePermission(PermissionCode.CompanyView)]
        public async Task<IActionResult> GetCompaniesAsync([FromQuery] AuthCompanyFilterDto filter)
        {
            var response = await companyService.GetCompaniesAsync(filter);
            return ApiResponse(response);
        }

        /// <summary>
        /// Switch the company based on the provided id.
        /// </summary>
        /// <param name="id">The company id.</param>
        /// <returns>The result for switch company.</returns>
        [HttpPost]
        [Route("companies/{id}/switch")]
        [AuthorizePermission(PermissionCode.CompanyManage)]
        public async Task<IActionResult> SwitchToCompanyAsync(Guid id)
        {
            var response = await companyService.SwitchToCompanyAsync(id);

            // Save the token to cookie as HTTP Only Mode
            if (response.Succeeded && !Equals(response.Data?.Token, null))
            {
                // Delete the existing token if any
                var uriHost = new Uri(Request.GetAbsoluteUrl());
                var cookieOptions = new CookieOptions
                {
                    Domain = uriHost.GetDomainName()
                };
                Response.Cookies.Delete(secretsConfig.JwtCookieName, cookieOptions);

                // Append the new token
                int.TryParse(secretsConfig.JwtExpiryDays, out var expiryDays);
                cookieOptions.Expires = DateTime.Now.AddDays(expiryDays);
                cookieOptions.HttpOnly = true;
                cookieOptions.Secure = true;
                cookieOptions.SameSite = SameSiteMode.None;
                Response.Cookies.Append(secretsConfig.JwtCookieName, response.Data?.Token, cookieOptions);
            }
            return ApiResponse(response);
        }
    }
}
