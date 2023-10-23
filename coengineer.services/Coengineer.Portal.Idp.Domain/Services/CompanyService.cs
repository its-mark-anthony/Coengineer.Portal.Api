using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.DataLayer.Queries;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class CompanyService : EntityServiceBase, ICompanyService
    {
        private readonly IUserContext userContext;
        private readonly ICompanyQuery companyQuery;
        private readonly IAccountService accountService;
        private readonly UserManager<AuthUser> userManager;

        public CompanyService(
            ILogger<CompanyService> logger,
            IMapper mapper,
            AuthDbContext context,

            IUserContext userContext,
            ICompanyQuery companyQuery,
            IAccountService accountService,
            UserManager<AuthUser> userManager)
            : base(context, mapper, logger)
        {
            this.userContext = userContext;
            this.companyQuery = companyQuery;
            this.accountService = accountService;
            this.userManager = userManager;
        }

        public async Task<Response<List<AuthCompanyDto>>> GetActiveCompaniesAsync()
        {
            try
            {
                var companies = await companyQuery
                    .GetQuery(new CompanyQueryFilter ()
                    {
                        IsActive = true,
                        ShowAll = true,
                    })
                    .ToListAsync();

                return Response<List<AuthCompanyDto>>.Success(companies, companyQuery.GetTotalCount());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<AuthCompanyDto>>.BadRequestError(
                    new Error(ErrorCode.BadRequest, "Unable to get the list of companies."));
            }
        }

        public async Task<Response<List<AuthCompanyDto>>> GetCompaniesAsync(AuthCompanyFilterDto filter)
        {
            try
            {
                var queryFilter = Mapper.Map<CompanyQueryFilter>(filter);
                var companies = await companyQuery
                    .GetQuery(queryFilter)
                    .ToListAsync();

                return Response<List<AuthCompanyDto>>.Success(companies, companyQuery.GetTotalCount());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<AuthCompanyDto>>.BadRequestError(
                    new Error(ErrorCode.BadRequest, "Unable to get the list of companies."));
            }
        }

        public async Task<Response<LoginDto>> SwitchToCompanyAsync(Guid id)
        {
            try
            {
                // Get the company provided
                var companyFilter = new CompanyQueryFilter() { Id = id };
                var company = await companyQuery.GetQuery(companyFilter).FirstOrDefaultAsync();
                if (company == null)
                {
                    return Response<LoginDto>.BadRequestError(
                        new Error(ErrorCode.CompanyNotFound, "Company does not exists."));
                }

                // Get User Information
                var userInfo = await userManager.FindByEmailAsync(userContext.Email);
                if (Equals(userInfo, null))
                {
                    throw new RequestException(
                        ErrorCode.UserNotFound,
                        $"Unable to find user with username: {userContext.Email}");
                }

                // Generate token and replace the company claim based on the target company id.
                var userClaims = await accountService.GetUserClaimsAsync(userInfo, id);
                var generatedToken = accountService.GenerateTokenByUserInfo(userInfo, userClaims);

                var resultDto = new LoginDto()
                {
                    Token = generatedToken.ToString(),
                    Succeeded = true
                };

                return Response<LoginDto>.Success(resultDto);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<LoginDto>.BadRequestError(
                    new Error(ErrorCode.BadRequest, "Unable to switch the company."));
            }
        }
    }
}
