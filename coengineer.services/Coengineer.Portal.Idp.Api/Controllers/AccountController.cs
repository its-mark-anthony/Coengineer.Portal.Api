using System;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Api.Controllers
{
    [ApiController]
    [Route(ApiConstants.ApiRouteAccount)]
    public class AccountController : ApiControllerBase
    {
        private readonly IEnvironmentService _environmentService;
        private readonly IAccountService _accountService;

        public AccountController(
            ILogger<AccountController> logger,
            IEnvironmentService environmentService,
            IAccountService accountService)
            : base(logger)
        {
            _environmentService = environmentService;
            _accountService = accountService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateUserAsync([FromBody] UserRequestDto entity)
        {
            var response = await _accountService.CreateUserAsync(entity);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto entity)
        {
            var response = await _accountService.LoginAsync(entity);

            // Save the token to cookie as HTTP Only Mode
            if (response.Succeeded && !Equals(response.Data?.Token, null))
            {
                int.TryParse(_environmentService.JwtExpiryDays, out var expiryDays);

                var uriHost = new Uri(Request.GetAbsoluteUrl());
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(expiryDays),
                    HttpOnly = true,
                    Domain = uriHost.GetDomainName(),
                    Secure = true,
                    SameSite = SameSiteMode.None // Disable for localhost
                };
                Response.Cookies.Append(_environmentService.JwtCookieName, response.Data?.Token, cookieOptions);
            }

            // Remove the token from the response so it wont be visible.
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            var response = await _accountService.LogoutAsync();
            var uriHost = new Uri(Request.GetAbsoluteUrl());
            var cookieOptions = new CookieOptions
            {
                Domain = uriHost.GetDomainName()
            };

            Response.Cookies.Delete(_environmentService.JwtCookieName, cookieOptions);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("confirm-email/generate")]
        public async Task<IActionResult> GenerateConfirmEmailAsync([FromBody] GenerateConfirmEmailRequestDto request)
        {
            var response = await _accountService.GenerateConfirmEmailAsync(request);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("confirm-email")]
        public async Task<IActionResult> ConfirmEmailAsync([FromBody] ConfirmEmailRequestDto request)
        {
            var response = await _accountService.ConfirmEmailAsync(request);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("reset-password/generate")]
        public async Task<IActionResult> GenerateResetPasswordEmailAsync([FromBody] GenerateResetPasswordEmailRequestDto request)
        {
            var response = await _accountService.GenerateResetPasswordEmailAsync(request);
            return ApiResponse(response);
        }

        [HttpPost]
        [Route("reset-password")]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordRequestDto request)
        {
            var response = await _accountService.ResetPasswordAsync(request);
            return ApiResponse(response);
        }
    }
}
