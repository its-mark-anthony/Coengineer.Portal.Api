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
    public class ApprovalMappingService : EntityService, IApprovalMappingService
    {
        private readonly UsersDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalMappingService(UsersDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApprovalMappingDetailsDto>> GetApprovalMappingAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalMappingQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<ApprovalMappingDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalMappingDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalMappingDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalMappingDto>> GetAllApprovalMappingsAsync()
        {
            try
            {
                var queryRequest = new GetApprovalMappingsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<ApprovalMappingDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApprovalMappingDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalMappingDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalMappingDto>> SearchApprovalMappingsAsync(DbRequest request)
        {
            // TODO: Replace this with an actual SearchQuery
            try
            {
                var queryRequest = new GetApprovalMappingsQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<ApprovalMappingDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApprovalMappingDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApprovalMappingDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalMappingDto>> CreateApprovalMappingAsync(ApprovalMappingCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<ApprovalMapping>(createEntity);
                var createRequest = new CreateApprovalMappingCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalMappingCreationError };
                    return ResponseEntityError<ApprovalMappingDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalMappingDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalMappingDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalMappingDto>> UpdateApprovalMappingAsync(Guid id, ApprovalMappingUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetApprovalMappingQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<ApprovalMappingDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateApprovalMappingCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalMappingUpdateError };
                    return ResponseEntityError<ApprovalMappingDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalMappingDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalMappingDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalMappingDto>> DeleteApprovalMappingAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalMappingQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseEntityError<ApprovalMappingDto>(error);
                }

                var payload = new ApprovalMapping() { Id = queryResult.Result.Id, IsDeleted = true };
                var deleteRequest = new DeleteApprovalMappingCommand(payload, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalMappingDeletionError };
                    return ResponseEntityError<ApprovalMappingDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApprovalMappingDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalMappingDto>(error);
            }
        }
    }
}
