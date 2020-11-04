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
    public class ApprovalPathService :
        EntityServiceBase<AdministrationDbContext,
            ApprovalPath,
            ApprovalPathDto,
            ApprovalPathDto,
            ApprovalPathCreateDto,
            ApprovalPathUpdateDto>, IApprovalPathService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override async Task<ServiceEntityResponse<ApprovalPathDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = _mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(_context, approvalPath);
            var approvalPathResult = await approvalPathCreate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ApprovalPathDto>(error);
            }

            return ResponseEntity(_mapper.Map<ApprovalPathDto>(approvalPathResult.Result.FirstOrDefault()));
        }

        public override async Task<ServiceEntityResponse<ApprovalPathDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            // Clear the approval path items first before we update the entity
            var approvalItemCriteria = new ApprovalPathItemsCriteria() { ApprovalPathId = id };
            var approvalItemsQuery = new GetApprovalPathItemsQuery(_context, approvalItemCriteria);
            var approvalItemsResult = await approvalItemsQuery.ExecuteQueryAsync();
            if (approvalItemsResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalItemsResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDto>(error);
            }

            if (!approvalItemsResult.Result.IsNullOrEmpty())
            {
                var approvalItemsDeleteQuery = new DeleteEntitiesCommand<ApprovalPathItem>(
                    _context, approvalItemsResult.Result.ToArray());
                await approvalItemsDeleteQuery.ExecuteAsync();
            }

            // Update the corresponding approval-path together with its approval-items
            var queryRequest = new GetEntityQuery<ApprovalPath>(_context, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDto>(error);
            }

            var approvalPath = _mapper.Map(updateEntity, queryResult.Result);
            var approvalPathUpdate = new UpdateEntitiesCommand<ApprovalPath>(_context, approvalPath);
            var approvalPathResult = await approvalPathUpdate.ExecuteAsync();
            if (approvalPathResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalPathResult.ErrorMessage
                };
                return ResponseEntityError<ApprovalPathDto>(error);
            }

            var mappedResult = _mapper.Map<ApprovalPathDto>(approvalPathResult.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathByUserModule(Guid userId, Guid moduleId)
        {
            try
            {
                var approverQuery = new GetApprovalPathOfUserQuery(_context, userId, moduleId);
                var approverResult = await approverQuery.ExecuteQueryAsync();
                if (approverResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ApprovalPathDto>(error);
                }
                if (approverResult.Result == null)
                    return ResponseEntity<ApprovalPathDto>(null);

                return ResponseEntity(_mapper.Map<ApprovalPathDto>(approverResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ApprovalPathDto>(error);
            }
        }
    }
}
