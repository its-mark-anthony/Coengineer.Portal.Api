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
    public class ApproverService
        : EntityServiceBase<AdministrationDbContext,
            Approver,
            ApproverDto,
            ApproverDto,
            ApproverCreateDto,
            ApproverUpdateDto,
            ApproversCriteria>, IApproverService
    {
        public ApproverService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }


        public override async Task<ServiceCollectionResponse<ApproverDto>> GetEntitiesAsync(
            DbRequest<ApproversCriteria> request)
        {
            request.Criteria.IncludeUser = true;
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return ResponseCollectionError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<List<ApproverDto>>(approverResult.Result);
            return ResponseCollection(mappedResult, approverResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ApproverDto>> GetEntityAsync(Guid id)
        {
            var approverCriteria = new ApproversCriteria()
            {
                Id = id,
                IncludeUser = true
            };
            var request = new DbRequest<ApproversCriteria>(approverCriteria);
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(approverResult.Result);
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceEntityResponse<ApproverDto>> GetApproverByUserAsync(Guid userId)
        {
            var queryCriteria = new ApproversCriteria() { UserId = userId };
            var queryRequest = new DbRequest<ApproversCriteria>(queryCriteria);
            var query = new GetApproversQuery(DbContext, queryRequest);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError)
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(result.Result.FirstOrDefault());
            return ResponseEntity(mappedResult);
        }

        public async Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync()
        {
            var queryCriteria = new UsersCriteria()
            {
                AvailableForApprover = true
            };
            var queryRequest = new DbRequest<UsersCriteria>(queryCriteria);
            var query = new GetUsersQuery(DbContext, queryRequest);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return ResponseCollectionError<UserDto>(error);
            }

            var mappedResult = Mapper.Map<IEnumerable<UserDto>>(queryResult.Result);
            return ResponseCollection(mappedResult.ToList(), queryResult.TotalCount);
        }
    }
}
