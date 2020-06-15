using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Administration.DataLayer;
using System.Linq;

namespace Coengineer.Portal.Administration
{
    public class ApproverService : EntityService, IApproverService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ApproverService(AdministrationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceCollectionResponse<ApproverDto>> GetAllApproversAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetApproversQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<ApproverDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ApproverDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ApproverDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> GetApproverAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetApproverQuery(_context, id);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                return ResponseEntity(_mapper.Map<ApproverDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApproverDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ApproverDto>> CreateApproverAsync(ApproverCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<Approver>(createEntity);
                var createRequest = new CreateApproverCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApproverCreationError) };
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
                var queryRequest = new GetApproverQuery(_context, id, false);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateApproverCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApproverUpdateError) };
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
                var queryRequest = new GetApproverQuery(_context, id, false);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<ApproverDto>(error);
                }

                var deleteRequest = new DeleteApproverCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApproverDeletionError) };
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

        public async Task<ServiceEntityResponse<ApprovalPathSummaryDto>> GetPathSummaryAsync(Guid moduleId)
        {
            try
            {
                var loggedUserId = UserContext.GetInstance().UserId;

                var approverQuery = new GetApproverByUserIdQuery(_context, loggedUserId);
                var approverResult = await approverQuery.ExecuteQueryAsync();
                if (approverResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError) };
                    return ResponseEntityError<ApprovalPathSummaryDto>(error);
                }

                var approvalPathItemQuery = new GetApprovalPathItemsByApproverIdQuery(_context, approverResult.Result.Id);
                var approvalPathItemResult = await approvalPathItemQuery.ExecuteQueryAsync();
                if (approvalPathItemResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApprovalPathItemRetrieveByApproverIdError) };
                    return ResponseEntityError<ApprovalPathSummaryDto>(error);
                }

                var approvalPathItemIds = approvalPathItemResult.Result.Select(approvalPathItem => approvalPathItem.ApprovalPathId);
                var approvalPathQuery = new GetBatchApprovalPathQuery(_context, approvalPathItemIds);
                var approvalPathResult = await approvalPathQuery.ExecuteQueryAsync();
                if (approvalPathItemResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.ApprovalPathRetrieveError) };
                    return ResponseEntityError<ApprovalPathSummaryDto>(error);
                }

                var approvalPathIds = approvalPathResult.Result.Select(approvalPath => approvalPath.Id);
                var userModuleApprovalPathQuery = new GetUserModuleApprovalPathsByApprovalPathIdsQuery(_context, approvalPathIds);
                var userModuleApprovalPathResult = await userModuleApprovalPathQuery.ExecuteQueryAsync();
                if (userModuleApprovalPathResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(AdministrationResource.UserModuleApprovalPathRetrieveByApproverPathIdError) };
                    return ResponseEntityError<ApprovalPathSummaryDto>(error);
                }

                var userModuleApprovalPaths = userModuleApprovalPathResult.Result.Where(userModuleApprovalPath => userModuleApprovalPath.ModuleId == moduleId);
                var approvalPathId = userModuleApprovalPaths.FirstOrDefault() == null ? Guid.Empty : userModuleApprovalPaths.FirstOrDefault().ApprovalPathId;
                var approvalPathItem = approvalPathItemResult.Result.FirstOrDefault(a => a.ApproverId == approverResult.Result.Id && a.ApprovalPathId == approvalPathId);

                var approverDto = new ApprovalPathSummaryDto()
                {
                    ApprovalOrderNumber = approvalPathItem == null ? 0 : approvalPathItem.ApprovalOrderNumber,
                    UserIds = userModuleApprovalPaths.Select(userModuleApprovalPath => userModuleApprovalPath.UserId)
                };

                return ResponseEntity<ApprovalPathSummaryDto>(approverDto);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathSummaryDto>(error);
            }
        }
    }
}
