using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration
{
    public class UserService : EntityService, IUserService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUserContext _userContext;

        public UserService(
            AdministrationDbContext context, 
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _userContext = UserContext.GetInstance();
        }

        public async Task<ServiceCollectionResponse<UserDto>> GetAllUsersAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetUsersQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<UserDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<UserDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<UserDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> GetUserAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetUserQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<UserDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                // Get the user identitiy
                var queryClause = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.EqualsOperator)
                    .SetProperty(nameof(_userContext.Email), _userContext.Email)
                    .BuildExpressionQuery();

                var queryRequest = new GetUsersQuery(_context, new DbRequest(queryClause));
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
                    var userEntity = _mapper.Map<DataLayer.User>(_userContext);
                    var createRequest = new CreateUserCommand(_context, userEntity);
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

                return ResponseEntity(_mapper.Map<UserIdentityDto>(userInfo));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserIdentityDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserDto>> CreateUserAsync(UserCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.User>(createEntity);
                var createRequest = new CreateUserCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserCreationError)
                    };
                    return ResponseEntityError<UserDto>(error);
                }

                return ResponseEntity(_mapper.Map<UserDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserDto>> UpdateUserAsync(Guid id, UserUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetUserQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateUserCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserUpdateError)
                    };
                    return ResponseEntityError<UserDto>(error);
                }

                return ResponseEntity(_mapper.Map<UserDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserDto>> DeleteUserAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetUserQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<UserDto>(error);
                }

                var deleteRequest = new DeleteUserCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserDeletionError)
                    };
                    return ResponseEntityError<UserDto>(error);
                }

                return ResponseEntity(_mapper.Map<UserDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<UserDto>(error);
            }
        }
    }
}
