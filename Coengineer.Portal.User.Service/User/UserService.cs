using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;
using Coengineer.Portal.User.DataLayer;

namespace Coengineer.Portal.User.Service
{
    public class UserService : EntityService, IUserService
    {
        private readonly UsersDbContext _context;
        private readonly IMapper _mapper;

        public UserService(UsersDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> GetUser(Guid id)
        {
            try
            {
                var queryRequest = new GetUserQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<UserDto>> GetUsers(DbRequest request)
        {
            try
            {
                var queryRequest = new GetUsersQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<UserDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<UserDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<UserDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<UserDto>> CreateUser(UserCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.User>(createEntity);
                var createRequest = new CreateUserCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.UserCreationError };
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

        public async Task<ServiceEntityResponse<UserDto>> UpdateUser(Guid id, UserUpdateDto updateEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.User>(updateEntity);
                var updateRequest = new UpdateUserCommand(id, payload, _mapper, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.UserUpdateError };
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

        public async Task<ServiceEntityResponse<UserDto>> DeleteUser(Guid id)
        {
            try
            {
                var deleteRequest = new DeleteUserCommand(id, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.UserDeletionError };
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
