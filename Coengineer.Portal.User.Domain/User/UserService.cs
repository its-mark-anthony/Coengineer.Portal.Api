using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;
using Coengineer.Portal.User.DataLayer;

namespace Coengineer.Portal.User.Domain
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

        public async Task<ServiceEntityResponse<UserDetailsDto>> GetUserAsync(Guid id)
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

        public async Task<ServiceCollectionResponse<UserDto>> GetAllUsersAsync()
        {
            try
            {
                var queryRequest = new GetUsersQuery(_context);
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

        public async Task<ServiceCollectionResponse<UserDto>> SearchUsersAsync(DbRequest request)
        {
            // TODO: Replace this with an actual SearchQuery
            try
            {
                var queryRequest = new GetUsersQuery(_context);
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

        public async Task<ServiceEntityResponse<UserDto>> CreateUserAsync(UserCreateDto createEntity)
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

        public async Task<ServiceEntityResponse<UserDto>> UpdateUserAsync(Guid id, UserUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetUserQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<UserDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateUserCommand(queryResult.Result, _mapper, _context);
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

        public async Task<ServiceEntityResponse<UserDto>> DeleteUserAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetUserQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<UserDto>(error);
                }

                var payload = new DataLayer.User() { Id = queryResult.Result.Id, IsDeleted = true };
                var deleteRequest = new DeleteUserCommand(payload, _context);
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
