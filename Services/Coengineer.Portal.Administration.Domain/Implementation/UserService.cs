using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public class UserService : EntityServiceBase<
        AdministrationDbContext, 
        User, 
        UserDto, 
        UserDetailsDto, 
        UserCreateDto, 
        UserUpdateDto>, IUserService
    {
        private readonly IUserContext _userContext;

        public UserService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
            _userContext = UserContext.GetInstance();
        }

        /// <summary>
        /// Gets the user identity information
        /// </summary>
        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                // Get the user identitiy
                var queryClause = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.EqualsOperator)
                    .SetProperty(nameof(_userContext.Email), _userContext.Email)
                    .BuildExpressionQuery();

                var queryRequest = new GetEntitiesQuery<User>(DbContext, new DbRequest(queryClause));
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserIdentityDto>(error);
                }

                // Create the user if doesn't exist on database
                var userInfo = queryResult.Result.FirstOrDefault();
                if (Equals(userInfo, null))
                {
                    var userEntity = Mapper.Map<User>(DbContext);
                    var createRequest = new CreateEntityCommand<User>(DbContext, userEntity);
                    var createResult = await createRequest.ExecuteAsync();

                    if (createResult.Failed)
                    {
                        var error = new ErrorBase() {
                            Code = ErrorCode.DatabaseError,
                            Message = Resource.GetString(CoreResource.DatabaseIssue)
                        };
                        return ResponseEntityError<UserIdentityDto>(error);
                    }
                    userInfo = createResult.Result;
                }

                return ResponseEntity(Mapper.Map<UserIdentityDto>(userInfo));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserIdentityDto>(error);
            }
        }
    }
}
