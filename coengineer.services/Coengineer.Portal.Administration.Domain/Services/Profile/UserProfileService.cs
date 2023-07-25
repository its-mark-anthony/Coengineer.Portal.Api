using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class UserProfileService : EntityServiceBase<AdministrationDbContext>, IUserProfileService
    {
        private readonly IUserDetailsQuery _userDetailsQuery;

        public UserProfileService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<UserProfileService> logger,

            IUserDetailsQuery userDetailsQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _userDetailsQuery = userDetailsQuery;
        }

        public async Task<Response<UserDetailsDto>> GetUserProfileAsync()
        {
            try
            {
                var userDetail = await Task.Run(() => _userDetailsQuery
                    .GetQuery(new UserDetailsCriteria() { Id = UserContext.UserId })
                    .FirstOrDefault());

                return Response<UserDetailsDto>.Success(userDetail);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<UserDetailsDto>.BadRequestError(
                    $"Error while retrieving user with id {UserContext.UserId}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchUserProfileAsync(
            Guid id,
            UserPatchDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<User>(id, payload);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching user with id {id}.");
            }
        }
    }
}
