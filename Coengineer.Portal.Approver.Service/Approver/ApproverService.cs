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
    public class ApproverService : EntityService, IApproverService
    {
        private readonly ApproversDbContext _context;
        private readonly IMapper _mapper;

        public ApproverService(ApproversDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ApproverDetailsDto>> GetApprover(Guid id)
        {
            try
            {
                var queryRequest = new GetApproverQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<ApproverDto>> GetApprovers(DbRequest request)
        {
            try
            {
                var queryRequest = new GetApproversQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceEntityResponse<ApproverDto>> CreateApprover(ApproverCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Approver>(createEntity);
                var createRequest = new CreateApproverCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApproverCreationError };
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

        public async Task<ServiceEntityResponse<ApproverDto>> UpdateApprover(Guid id, ApproverUpdateDto updateEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Approver>(updateEntity);
                var updateRequest = new UpdateApproverCommand(id, payload, _mapper, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApproverUpdateError };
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

        public async Task<ServiceEntityResponse<ApproverDto>> DeleteApprover(Guid id)
        {
            try
            {
                var deleteRequest = new DeleteApproverCommand(id, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ApproverDeletionError };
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
