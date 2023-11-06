using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.DataLayer.Queries;
using Coengineer.Portal.Idp.Infrastructure;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Coengineer.Portal.Idp.Domain
{
    public class AccountService : EntityServiceBase, IAccountService
    {
        private readonly IEmailService _emailService;
        private readonly ITokenService _tokenService;
        private readonly IRoleService _roleService;
        private readonly ICompanyQuery _companyQuery;

        private readonly SignInManager<AuthUser> _signInManager;
        private readonly UserManager<AuthUser> _userManager;
        private readonly RoleManager<AuthRole> _roleManager;

        public AccountService(
            ILogger<AccountService> logger,
            IMapper mapper,
            ITokenService tokenService,
            IEmailService emailService,
            IRoleService roleService,
            ICompanyQuery companyQuery,
            AuthDbContext context,
            SignInManager<AuthUser> signInManager,
            UserManager<AuthUser> userManager,
            RoleManager<AuthRole> roleManager)
            : base(context, mapper, logger)
        {
            _emailService = emailService;
            _tokenService = tokenService;
            _roleService = roleService;
            _companyQuery = companyQuery;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<Response<AuthUserDto>> CreateUserAsync(AuthUserRequestDto request)
        {
            try
            {

                // Validate company and tenant existence
                var company = await _companyQuery
                    .GetQuery(new CompanyQueryFilter()
                    {
                        Id = request.CompanyId,
                        ShowAll = true
                        //TenantId = request.TenantId
                    })
                    .FirstOrDefaultAsync();
                if (company == null)
                {
                    var message = $"Unable to find the company: {request.CompanyId}";
                    Logger.LogError(message);
                    return Response<AuthUserDto>.Error(HttpStatusCode.BadRequest);
                }

                // Note: Initially set Tenant based on Company, need to improve based on user registration.
                request.TenantId = company.TenantId;

                // Create User Information
                var userInfo = Mapper.Map<AuthUserRequestDto, AuthUser>(request);
                var dbResult = await _userManager.CreateAsync(userInfo, request.Password);
                if (!dbResult.Succeeded)
                {
                    throw new RequestException(dbResult.Errors.Select(error => error.Description).ToArray());
                }

                // Add User to Role
                var roleRequest = await _userManager.AddToRoleAsync(userInfo, AuthConstants.RoleInternalUser);
                if (!roleRequest.Succeeded)
                {
                    throw new RequestException(roleRequest.Errors.Select(error => error.Description).ToArray());
                }

                // Send email verification code
                var verifyEmailRequest = await GenerateConfirmEmailAsync(request);
                if (!verifyEmailRequest.Succeeded)
                {
                    throw new RequestException(roleRequest.Errors.Select(error => error.Description).ToArray());
                }

                // Add User Claims
                var userClaims = new List<Claim>()
                {
                    new Claim(AuthClaims.UserId, userInfo.Id),
                    new Claim(AuthClaims.GivenName, userInfo.FirstName),
                    new Claim(AuthClaims.Surname, userInfo.LastName),
                    new Claim(AuthClaims.Email, userInfo.Email),
                    new Claim(AuthClaims.MobilePhone, userInfo.PhoneNumber ?? string.Empty),
                    new Claim(AuthClaims.Role, AuthConstants.RoleInternalUser)
                };
                await _userManager.AddClaimsAsync(userInfo, userClaims);

                var userDto = Mapper.Map<AuthUser, AuthUserDto>(userInfo);
                return Response<AuthUserDto>.Success(userDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthUserDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthUserDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<LoginDto>> LoginAsync(LoginRequestDto loginRequest)
        {
            try
            {
                // Get User Information
                var userInfo = await _userManager.FindByNameAsync(loginRequest.UserName);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"User not found {loginRequest.UserName}.");
                }

                var changePasswordResult = await ChangePasswordtoDefaultAsync(userInfo);

                // Validate if user can sign-in, means it needs to check if email or phone number is confirmed.
                var canSignInResult = await _signInManager.CanSignInAsync(userInfo);
                if (!canSignInResult)
                {
                    if (!userInfo.EmailConfirmed)
                    {
                        throw new RequestException(
                            ErrorCode.EmailNotConfirmed,
                            "User email not confirmed.");
                    }
                    throw new RequestException("Unable to sign in user account.");
                }

                // Note: Change it to CheckPasswordSignInAsync instead of PasswordSignInAsync due to default generation of cookie
                // Reference: https://github.com/openiddict/openiddict-core/issues/578
                var result = await _signInManager.CheckPasswordSignInAsync(
                    user: userInfo,
                    password: loginRequest.Password,
                    lockoutOnFailure: false
                );
                if (!result.Succeeded)
                {
                    throw new RequestException(
                        ErrorCode.InvalidUserAccount,
                        "Invalid user account provided.");
                }

                // Generate token when sign in was successfull
                var userClaims = await GetUserClaimsAsync(userInfo, userInfo.CompanyId);
                var generatedToken = GenerateTokenByUserInfo(userInfo, userClaims);

                var resultDto = Mapper.Map<SignInResult, LoginDto>(result);
                resultDto.Token = generatedToken.ToString();
                return Response<LoginDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<LoginDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<LoginDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthIdentityResultDto>> LogoutAsync()
        {
            try
            {
                // Sign out the current user
                await _signInManager.SignOutAsync();
                var resultDto = await Task.Run(() => new AuthIdentityResultDto());
                return Response<AuthIdentityResultDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthIdentityResultDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthIdentityResultDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<bool>> GenerateConfirmEmailAsync(GenerateConfirmEmailRequestDto request)
        {
            try
            {
                // Get User information
                var userInfo = await _userManager.FindByEmailAsync(request.Email);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"User not found {request.Email}.");
                }
                else if (userInfo?.EmailConfirmed == true)
                {
                    throw new RequestException("Email already confirmed.");
                }

                // Generate Callback URL
                var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(userInfo);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(emailToken));

                var queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString.Add("id", userInfo.Id);
                queryString.Add("token", encodedToken);
                var callbackUrl = $"{request.ConfirmEmailUrl}?{queryString}";

                // Send Email Verification Code
                var confirmEmail = new EmailMessage(EmailType.ConfirmEmail, userInfo.Email, callbackUrl);
                await _emailService.SendEmailAsync(confirmEmail);
                return Response<bool>.Success(true);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<bool>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<bool>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthIdentityResultDto>> ConfirmEmailAsync(ConfirmEmailRequestDto request)
        {
            try
            {
                // Find User based on provided request
                var userInfo = await _userManager.FindByIdAsync(request.Id);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"User not found {request.Id}.");
                }
                var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));

                // Verify Code Provided
                var verifyResult = await _userManager.VerifyUserTokenAsync(userInfo,
                    _userManager.Options.Tokens.EmailConfirmationTokenProvider,
                    UserManager<AuthUser>.ConfirmEmailTokenPurpose,
                    decodedToken);
                if (!verifyResult)
                {
                    throw new RequestException(
                        ErrorCode.InvalidTokenProvided,
                        "Invalid token provided.");
                }

                // Execute confirmation of token
                var confirmResult = await _userManager.ConfirmEmailAsync(userInfo, decodedToken);
                if (!confirmResult.Succeeded)
                {
                    throw new RequestException(
                        ErrorCode.InvalidConfirmEmailToken,
                        "User account confirmation email token invalid.");
                }

                var resultDto = Mapper.Map<AuthIdentityResultDto>(confirmResult);
                return Response<AuthIdentityResultDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                Logger.LogError(ex.Message, request.Id, request.Token);

                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthIdentityResultDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthIdentityResultDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<bool>> GenerateResetPasswordEmailAsync(GenerateResetPasswordEmailRequestDto request)
        {
            try
            {
                // Get User information
                var userInfo = await _userManager.FindByEmailAsync(request.Email);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"Unable to find user {request.Email}.");
                }

                // Generate Callback URL
                var passwordToken = await _userManager.GeneratePasswordResetTokenAsync(userInfo);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(passwordToken));

                var queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString.Add("id", userInfo.Id);
                queryString.Add("token", encodedToken);
                var callbackUrl = $"{request.ResetPasswordUrl}?{queryString}";

                // Send Email Reset Password Token
                var verifyEmail = new EmailMessage(EmailType.ResetPassword, userInfo.Email, callbackUrl);
                await _emailService.SendEmailAsync(verifyEmail);
                return Response<bool>.Success(true);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                   .Select(errorMessage => new Error(ex.Code, errorMessage))
                   .ToArray();
                return Response<bool>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<bool>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        private async Task<Response<AuthIdentityResultDto>> ChangePasswordtoDefaultAsync(AuthUser userInfo)
        {
            var passwordToken = await _userManager.GeneratePasswordResetTokenAsync(userInfo);

            // Verify Code Provided
            var verifyResult = await _userManager.VerifyUserTokenAsync(userInfo,
                _userManager.Options.Tokens.PasswordResetTokenProvider,
                UserManager<AuthUser>.ResetPasswordTokenPurpose,
                passwordToken);
            if (!verifyResult)
            {
                throw new RequestException(
                    ErrorCode.InvalidTokenProvided,
                    "Invalid token provided.");
            }

            // Confirm reset password changes
            var confirmResult = await _userManager.ResetPasswordAsync(userInfo, passwordToken, "Portal99!");
            if (!confirmResult.Succeeded)
            {
                throw new RequestException(
                    ErrorCode.InvalidPasswordFormat,
                    "Password format incorrect.");
            }

            var resultDto = Mapper.Map<AuthIdentityResultDto>(confirmResult);
            return Response<AuthIdentityResultDto>.Success(resultDto);
        }

        public async Task<Response<AuthIdentityResultDto>> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            try
            {
                // Find User based on provided request
                var userInfo = await _userManager.FindByIdAsync(request.Id);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"Unable to find user {request.Id}.");
                }
                var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));

                // Verify Code Provided
                var verifyResult = await _userManager.VerifyUserTokenAsync(userInfo,
                    _userManager.Options.Tokens.PasswordResetTokenProvider,
                    UserManager<AuthUser>.ResetPasswordTokenPurpose,
                    decodedToken);
                if (!verifyResult)
                {
                    throw new RequestException(
                        ErrorCode.InvalidTokenProvided,
                        "Invalid token provided.");
                }

                // Confirm reset password changes
                var confirmResult = await _userManager.ResetPasswordAsync(userInfo, decodedToken, request.NewPassword);
                if (!confirmResult.Succeeded)
                {
                    throw new RequestException(
                        ErrorCode.InvalidPasswordFormat,
                        "Password format incorrect.");
                }

                var resultDto = Mapper.Map<AuthIdentityResultDto>(confirmResult);
                return Response<AuthIdentityResultDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                Logger.LogError(ex.Message, request.Id, request.Token);

                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthIdentityResultDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthIdentityResultDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthIdentityResultDto>> AssignUserRoleAsync(AuthUserRoleDto userRole)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await _userManager.FindByIdAsync(userRole.UserId);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"Unable to find user {userRole.UserId}.");
                }

                // Validate provided role ids
                var roleNames = new List<string>();
                foreach (var roleId in userRole.RoleIds)
                {
                    var roleInfo = await _roleManager.FindByIdAsync(roleId) ?? throw new RequestException(
                            ErrorCode.RoleNotFound,
                            $"Unable to find role {roleId}.");
                    roleNames.Add(roleInfo.Name);
                }

                // Assign user roles
                var result = await _userManager.AddToRolesAsync(userInfo, roleNames);
                var resultDto = Mapper.Map<AuthIdentityResultDto>(result);
                return Response<AuthIdentityResultDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthIdentityResultDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthIdentityResultDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public async Task<Response<AuthIdentityResultDto>> DeleteUserRoleAsync(AuthUserRoleDto userRole)
        {
            try
            {
                // Find user based on provided request
                var userInfo = await _userManager.FindByIdAsync(userRole.UserId);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"Unable to find user {userRole.UserId}.");
                }

                // Validate provided role ids
                var roleNames = new List<string>();
                foreach (var roleId in userRole.RoleIds)
                {
                    var roleInfo = await _roleManager.FindByIdAsync(roleId) ?? throw new RequestException(
                            ErrorCode.RoleNotFound,
                            $"Unable to find role {roleId}.");
                    roleNames.Add(roleInfo.Name);
                }

                // Assign user roles
                var result = await _userManager.RemoveFromRolesAsync(userInfo, roleNames);
                var resultDto = Mapper.Map<AuthIdentityResultDto>(result);
                return Response<AuthIdentityResultDto>.Success(resultDto);
            }
            catch (RequestException ex)
            {
                var errors = ex.Messages?
                    .Select(errorMessage => new Error(ex.Code, errorMessage))
                    .ToArray();
                return Response<AuthIdentityResultDto>.BadRequestError(errors);
            }
            catch (Exception ex)
            {
                return Response<AuthIdentityResultDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, ex.Message));
            }
        }

        public object GenerateTokenByUserInfo(AuthUser userInfo, IList<Claim> userClaims)
        {
            if (Equals(userInfo, null))
            {
                return null;
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenService.JwtPublicKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddDays(Convert.ToDouble(_tokenService.JwtExpiryDays));

            var generatedToken = new JwtSecurityToken(
                _tokenService.JwtValidIssuer,
                _tokenService.JwtValidAudience,
                claims: userClaims,
                expires: expires,
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(generatedToken);
        }

        public async Task<IList<Claim>> GetUserClaimsAsync(AuthUser userInfo, Guid? companyId)
        {
            var userClaims = await _userManager.GetClaimsAsync(userInfo);
            userClaims ??= new List<Claim>();

            // Append role claims
            var roleNames = await _userManager.GetRolesAsync(userInfo);
            foreach (var roleName in roleNames)
            {
                var roleClaims = await _roleService.GetClaimsAsync(roleName);
                if (roleClaims.Succeeded)
                    roleClaims.Data?.ForEach(claim => userClaims.Add(claim));
            }

            // Append company and tenant claims
            userClaims.Add(new Claim(AuthClaims.TenantId, userInfo.TenantId.ToString()));
            userClaims.Add(new Claim(AuthClaims.CompanyId, companyId?.ToString() ?? userInfo.CompanyId.ToString()));
            return userClaims;
        }

    }
}
