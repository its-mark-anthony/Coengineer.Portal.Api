using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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
        public ApprovalPathService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public override async Task<ServiceEntityResponse<ApprovalPathDto>> CreateEntityAsync(
            ApprovalPathCreateDto createEntity)
        {
            var approvalPath = Mapper.Map<ApprovalPathCreateDto, ApprovalPath>(createEntity);
            var approvalPathCreate = new CreateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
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

            return ResponseEntity(Mapper.Map<ApprovalPathDto>(approvalPathResult.Result.FirstOrDefault()));
        }

        public override async Task<ServiceEntityResponse<ApprovalPathDto>> UpdateEntityAsync(
            Guid id, ApprovalPathUpdateDto updateEntity)
        {
            // Clear the approval path items first before we update the entity
            var approvalItemCriteria = new ApprovalPathItemsCriteria() { ApprovalPathId = id };
            var approvalItemsQuery = new GetApprovalPathItemsQuery(DbContext, approvalItemCriteria);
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
                    DbContext, approvalItemsResult.Result.ToArray());
                await approvalItemsDeleteQuery.ExecuteAsync();
            }

            // Update the corresponding approval-path together with its approval-items
            var queryRequest = new GetEntityQuery<ApprovalPath>(DbContext, id);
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

            var approvalPath = Mapper.Map(updateEntity, queryResult.Result);
            var approvalPathUpdate = new UpdateEntitiesCommand<ApprovalPath>(DbContext, approvalPath);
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

            var mappedResult = Mapper.Map<ApprovalPathDto>(approvalPathResult.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }
    }
}
