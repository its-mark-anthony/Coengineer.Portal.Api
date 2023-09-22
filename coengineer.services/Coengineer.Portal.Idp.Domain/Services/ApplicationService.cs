using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.DataLayer.Queries;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Idp.Domain
{
    public class ApplicationService : EntityServiceBase, IApplicationService
    {
        private readonly IApplicationQuery applicationQuery;

        public ApplicationService(
            ILogger<ApplicationService> logger,
            IMapper mapper,
            AuthDbContext context,

            IApplicationQuery applicationQuery)
            : base(context, mapper, logger)
        {
            this.applicationQuery = applicationQuery;
        }

        public async Task<Response<List<AuthApplicationDto>>> GetApplicationsAsync(AuthApplicationFilterDto filter)
        {
            try
            {
                var queryFilter = Mapper.Map<ApplicationQueryFilter>(filter);
                var companies = await applicationQuery
                    .GetQuery(queryFilter)
                    .ToListAsync();

                return Response<List<AuthApplicationDto>>.Success(companies, applicationQuery.GetTotalCount());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<AuthApplicationDto>>.BadRequestError(
                    new Error(ErrorCode.BadRequest, "Unable to get the list of applications."));
            }
        }
    }
}
