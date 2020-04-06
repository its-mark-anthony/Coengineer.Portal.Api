using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Approver.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Approver.Service
{
    public class ApprovalPathService : EntityService, IApprovalPathService
    {
        private readonly ApproversDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalPathService(ApproversDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetApprovalPath(Guid id)
        {
            try
            {
                var queryRequest = new GetApprovalPathQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<ApprovalPathDto>> GetApprovalPaths(DbRequest request)
        {
            try
            {
                var queryRequest = new GetApprovalPathsQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceEntityResponse<ApprovalPathDto>> CreateApprovalPath(ApprovalPathCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.ApprovalPath>(createEntity);
                var createRequest = new CreateApprovalPathCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalPathCreationError };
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

        public async Task<ServiceEntityResponse<ApprovalPathDto>> UpdateApprovalPath(Guid id, ApprovalPathUpdateDto updateEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.ApprovalPath>(updateEntity);
                var updateRequest = new UpdateApprovalPathCommand(id, payload, _mapper, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalPathUpdateError };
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

        public async Task<ServiceEntityResponse<ApprovalPathDto>> DeleteApprovalPath(Guid id)
        {
            try
            {
                var deleteRequest = new DeleteApprovalPathCommand(id, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApprovalPathDeletionError };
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
