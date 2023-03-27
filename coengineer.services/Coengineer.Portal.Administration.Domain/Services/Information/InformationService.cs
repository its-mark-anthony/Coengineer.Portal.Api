using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class InformationService
        : EntityServiceBase<AdministrationDbContext>, IInformationService
    {
        private readonly IUserStatusQuery _userStatusQuery;

        public InformationService(
            AdministrationDbContext context,
            IMapper mapper,
            IUserStatusQuery userStatusQuery,

            ILogger<InformationService> logger)
            : base(context, context.UserContext, mapper, logger)
        {
            _userStatusQuery = userStatusQuery;
        }

        public async Task<Response<UserStatusDto>> GetUserStatusAsync()
        {
            try
            {
                var userStatus = await _userStatusQuery
                    .GetQuery(new UserStatusCriteria() { UserId = UserContext.UserId })
                    .FirstOrDefaultAsync();

                return Response<UserStatusDto>.Success(userStatus);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserStatusDto>.BadRequestError(
                    $"Error while retrieving user-notification.");
            }
        }
    }
}
