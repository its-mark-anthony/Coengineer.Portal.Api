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


        public async Task<ServiceCollectionResponse<ApproverDto>> GetEntitiesAsync(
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

        public async Task<ServiceEntityResponse<ApproverDto>> GetEntityAsync(Guid id)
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

        public async Task<ServiceEntityResponse<ApproverDto>> CreateEntityAsync(
            ApproverCreateDto createPayload)
        {
            var entity = Mapper.Map<Approver>(createPayload);
            var command = new CreateEntitiesCommand<Approver>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            return ResponseEntity(Mapper.Map<ApproverDto>(response.Result.FirstOrDefault()));
        }

        public async Task<ServiceEntityResponse<ApproverDto>> UpdateEntityAsync(
            Guid id, ApproverUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApproverDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Get the entity details first
            var request = new DbRequest<ApproversCriteria>(new ApproversCriteria() { Id = id });
            var query = new GetApproversQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }
            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApproverDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, response.Result.FirstOrDefault());
            var command = new UpdateEntitiesCommand<Approver>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedEntity = Mapper.Map<ApproverDto>(dbEntity);
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<ApproverDto>> DeleteEntityAsync(Guid entityId)
        {
            var request = new DbRequest<ApproversCriteria>(new ApproversCriteria() { Id = entityId });
            var query = new GetEntitiesQuery<Approver, ApproversCriteria>(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ApproverDto>(
                    Resource.GetString(CoreResource.EntityNotFound, entityId));
            }

            // Execute deletion
            var command = new DeleteEntitiesCommand<Approver>(DbContext, getResponse.Result.FirstOrDefault());
            var deleteResponse = await command.ExecuteAsync();
            if (deleteResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResponse.ErrorMessage
                };
                return ResponseEntityError<ApproverDto>(error);
            }

            var mappedEntity = Mapper.Map<ApproverDto>(getResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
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
