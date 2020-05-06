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
    public class ApproverService : EntityService, IApproverService
    {
        private readonly UsersDbContext _context;
        private readonly IMapper _mapper;

        public ApproverService(UsersDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApproverDetailsDto>> GetApproverAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApproverQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApproverDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApproverDto>> GetAllApproversAsync()
        {
            try
            {
                var queryRequest = new GetApproversQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<ApproverDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApproverDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApproverDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ApproverDto>> SearchApproversAsync(DbRequest request)
        {
            // TODO: Replace this with an actual SearchQuery
            try
            {
                var queryRequest = new GetApproversQuery(_context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<ApproverDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApproverDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApproverDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> CreateApproverAsync(ApproverCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Approver>(createEntity);
                var createRequest = new CreateApproverCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApproverCreationError) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApproverDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> UpdateApproverAsync(Guid id, ApproverUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetApproverQuery(id, _context, false);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateApproverCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApproverUpdateError) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApproverDto>(updateResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> DeleteApproverAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApproverQuery(id, _context, false);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                var deleteRequest = new DeleteApproverCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(UserResource.ApproverDeletionError) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApproverDto>(deleteResult.Result));
            }
            catch(Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDto>(error);
            }
        }
    }
}
