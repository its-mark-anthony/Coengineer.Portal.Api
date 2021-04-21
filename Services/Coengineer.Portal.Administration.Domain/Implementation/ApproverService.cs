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
        : EntityServiceBase<AdministrationDbContext>, IApproverService
    {
        public ApproverService(AdministrationDbContext context, IMapper mapper)
            : base(context, mapper) { }


        public async Task<Response<List<ApproverDto>>> GetEntitiesAsync(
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

        public async Task<Response<ApproverDto>> GetEntityAsync(Guid id)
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

        public async Task<Response<ApproverDto>> CreateEntityAsync(
            ApproverCreateDto createPayload)
        {
            var entity = Mapper.Map<Approver>(createPayload);
            var command = new CreateEntitiesCommand<Approver>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }

            return Response<ApproverDto>.Success(Mapper.Map<ApproverDto>(response.Data.FirstOrDefault()));
        }

        public async Task<Response<ApproverDto>> UpdateEntityAsync(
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

            // Get the entity details first
            var request = new Request<ApproversCriteria>(new ApproversCriteria() { Id = id });
            var query = new GetApproversQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }
            if (response.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ApproverDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, response.Data.FirstOrDefault());
            var command = new UpdateEntitiesCommand<Approver>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ApproverDto>(dbEntity);
            return Response<ApproverDto>.Success(mappedEntity);
        }

        public async Task<Response<ApproverDto>> DeleteEntityAsync(Guid entityId)
        {
            var request = new Request<ApproversCriteria>(new ApproversCriteria() { Id = entityId });
            var query = new GetApproversQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }
            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, entityId)
                };
                return Response<ApproverDto>.UnprocessableEntityError(error);
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Approver>(DbContext, getResponse.Data.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return Response<ApproverDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ApproverDto>(getResponse.Data.FirstOrDefault());
            return Response<ApproverDto>.Success(mappedEntity);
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
