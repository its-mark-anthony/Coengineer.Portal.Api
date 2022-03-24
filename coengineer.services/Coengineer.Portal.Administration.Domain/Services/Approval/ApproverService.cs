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

namespace Coengineer.Portal.Administration.Domain
{
    public class ApproverService
        : EntityServiceBase<AdministrationDbContext>, IApproverService
    {
        public ApproverService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }


        public async Task<Response<List<ApproverDto>>> GetApproversAsync(
            Request<ApproversCriteria> request)
        {
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return Response<List<ApproverDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApproverDto>>(approverResult.Data);
            return Response<List<ApproverDto>>.Success(mappedResult, approverResult.TotalCount);
        }

        public async Task<Response<ApproverDto>> GetApproverAsync(Guid id)
        {
            var approverCriteria = new ApproversCriteria() { Id = id };
            var request = new Request<ApproversCriteria>(approverCriteria);
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(approverResult.Data.FirstOrDefault());
            return Response<ApproverDto>.Success(mappedResult);
        }

        public async Task<Response<ApproverDto>> CreateApproverAsync(
            ApproverCreateDto createPayload)
        {
            return await CreateEntityAsync<
                Approver,
                ApproverCreateDto,
                ApproverDto>(createPayload);
        }

        public async Task<Response<ApproverDto>> UpdateApproverAsync(
            Guid id, ApproverUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<ApproverDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            return await UpdateEntityAsync<
                Approver,
                ApproverUpdateDto,
                ApproversCriteria,
                ApproverDto>(id, updatePayload);
        }

        public async Task<Response<ApproverDto>> DeleteEntityAsync(Guid entityId)
        {
            return await DeleteEntityAsync<
                Approver,
                ApproverDto>(entityId);
        }

        public async Task<Response<ApproverDto>> GetApproverByUserAsync(Guid userId)
        {
            var queryCriteria = new ApproversCriteria() { UserId = userId };
            var queryRequest = new Request<ApproversCriteria>(queryCriteria);
            var query = new GetApproversQuery(DbContext, queryRequest);
            var result = await query.ExecuteQueryAsync();
            if (result.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.ApproverRetrieveByUserIdError)
                };
                return Response<ApproverDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApproverDto>(result.Data.FirstOrDefault());
            return Response<ApproverDto>.Success(mappedResult);
        }

        public async Task<Response<List<UserDto>>> GetAvailableUsersAsync()
        {
            var queryCriteria = new UsersCriteria()
            {
                AvailableForApprover = true
            };
            var queryRequest = new Request<UsersCriteria>(queryCriteria);
            var query = new GetUsersQuery(DbContext, queryRequest);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<UserDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<IEnumerable<UserDto>>(queryResult.Data);
            return Response<List<UserDto>>.Success(mappedResult.ToList(), queryResult.TotalCount);
        }
    }
}
