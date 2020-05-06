using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.User.DataLayer;

namespace Coengineer.Portal.User.Domain
{
    public class ApprovalPathService : EntityService, IApprovalPathService
    {
        private readonly UsersDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalPathService(UsersDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalPathQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApprovalPathDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalPathDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalPathDto>> GetAllApprovalPathsAsync()
        {
            try
            {
                var queryRequest = new GetApprovalPathsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<ApprovalPathDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApprovalPathDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalPathDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalPathDto>> SearchApprovalPathsAsync(DbRequest request)
        {
            // TODO: Replace this with an actual SearchQuery
            try
            {
                var queryRequest = new GetApprovalPathsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<ApprovalPathDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApprovalPathDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> CreateApprovalPathAsync(ApprovalPathCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.ApprovalPath>(createEntity);
                var createRequest = new CreateApprovalPathCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApprovalPathCreationError) };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> UpdateApprovalPathAsync(Guid id, ApprovalPathUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetApprovalPathQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateApprovalPathCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApprovalPathUpdateError) };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> DeleteApprovalPathAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalPathQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                var deleteRequest = new DeleteApprovalPathCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApprovalPathDeletionError) };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
        }
    }
}
