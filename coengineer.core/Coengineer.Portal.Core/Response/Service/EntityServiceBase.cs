using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public abstract class EntityServiceBase<TDbContext> : IEntityServiceBase
        where TDbContext : DbContextBase
    {
        protected TDbContext DbContext { get; }
        protected IMapper Mapper { get; }
        protected ILogger Logger { get; }
        protected IUserContext UserContext { get; set; }

        public EntityServiceBase(
            TDbContext dbContext,
            IUserContext userContext,
            IMapper mapper,
            ILogger logger = null)
        {
            DbContext = dbContext;
            UserContext = userContext;
            Mapper = mapper;
            Logger = logger;
        }

        protected async Task<Response<IdResponseDto>> ApplyPatchAsync<TEntity>(Guid id, IPatchable patch)
            where TEntity : DbEntityIdBase
        {
            return await ApplyPatchAsync<TEntity>(id, patch, null);
        }

        protected async Task<Response<IdResponseDto>> ApplyPatchAsync<TEntity>(
            Expression<Func<TEntity, bool>> predicate, IPatchable patch)
            where TEntity : DbEntityIdBase
        {
            return await ApplyPatchAsync(Guid.Empty, patch, predicate);
        }

        protected async Task<Response<IdResponseDto>> ApplyPatchAsync<TEntity>(
            Guid id,
            IPatchable patch,
            Expression<Func<TEntity, bool>> predicate = null)
            where TEntity : DbEntityIdBase
        {
            try
            {
                // Get the entity details first
                var entityTable = DbContext.Set<TEntity>();
                var existingRecord = predicate == null ?
                    entityTable.FirstOrDefault(entity => entity.Id == id) :
                    entityTable.FirstOrDefault(predicate);
                if (existingRecord == null)
                {
                    var error = $"Cannot find record {id}.";
                    return Response<IdResponseDto>.NotFoundError(error);
                }

                // Patch entity
                var updatedRecord = Mapper.Map(patch, existingRecord);
                entityTable.UpdateRange(updatedRecord);

                var saveStatus = await DbContext.SaveChangesAsync();
                if (saveStatus < 0)
                {
                    var error = $"Unable to patch the record with id {id}.";
                    return Response<IdResponseDto>.BadRequestError(error);
                }

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = id });
            }
            catch (Exception ex)
            {
                var error = new Error()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return Response<IdResponseDto>.GatewayTimeoutError(error);
            }
        }

        protected async Task<Response<TDetailsDto>> CreateEntityAsync<TEntity, TCreateDto, TDetailsDto>(
            TCreateDto createEntity)
            where TEntity : DbEntityIdBase, new()
            where TCreateDto : class, new()
            where TDetailsDto : EntityBaseDto, new()
        {
            try
            {
                var createPayload = Mapper.Map<TEntity>(createEntity);
                var createRequest = new CreateEntitiesCommand<TEntity>(DbContext, createPayload);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = createResult.ErrorMessage
                    };
                    return Response<TDetailsDto>.BadRequestError(error);
                }

                var mappedEntity = Mapper.Map<TEntity, TDetailsDto>(
                    createResult.Data?.FirstOrDefault());

                return Response<TDetailsDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new Error()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return Response<TDetailsDto>.GatewayTimeoutError(error);
            }
        }

        protected async Task<Response<TDetailsDto>> UpdateEntityAsync<TEntity, TUpdateDto, TCriteria, TDetailsDto>(
            Guid id,
            TUpdateDto updateEntity)
            where TEntity : DbEntityIdBase, new()
            where TUpdateDto : class, new()
            where TCriteria : class, ISearchCriteria
            where TDetailsDto : EntityBaseDto, new()
        {
            try
            {
                // Get the entity details first
                var queryCriteria = new Request<TCriteria>();
                queryCriteria.Criteria.Id = id;

                var queryRequest = new GetEntitiesQuery<TEntity, TCriteria>(DbContext, queryCriteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                var obtainedEntity = queryResult.Data?.FirstOrDefault();
                if (queryResult.Failed || Equals(obtainedEntity, null))
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.NotFound,
                        Message = queryResult.ErrorMessage
                    };
                    return Response<TDetailsDto>.UnprocessableEntityError(error);
                }

                // Update entity
                var dbEntity = Mapper.Map(updateEntity, obtainedEntity);
                var updateRequest = new UpdateEntitiesCommand<TEntity>(DbContext, dbEntity);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = updateResult.ErrorMessage
                    };
                    return Response<TDetailsDto>.UnprocessableEntityError(error);
                }

                var mappedEntity = Mapper.Map<TEntity, TDetailsDto>(
                    updateResult.Data?.FirstOrDefault());

                return Response<TDetailsDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new Error()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return Response<TDetailsDto>.GatewayTimeoutError(error);
            }
        }

        protected async Task<Response<TDetailsDto>> DeleteEntityAsync<TEntity, TDetailsDto>(Guid id)
            where TEntity : DbEntityIdBase, new()
            where TDetailsDto : EntityBaseDto, new()
        {
            try
            {
                // Get the entity details first
                var obtainedEntity = DbContext.Set<TEntity>().FirstOrDefault(entity => entity.Id == id);
                if (Equals(obtainedEntity, null))
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.NotFound,
                        Message = Resource.GetString(CoreResource.EntityNotFound, id)
                    };
                    return Response<TDetailsDto>.UnprocessableEntityError(error);
                }

                // Execute deletion of entity
                var deleteRequest = new DeleteEntitiesCommand<TEntity>(DbContext, obtainedEntity);
                var deleteResult = await deleteRequest.ExecuteAsync();
                if (deleteResult.Failed)
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.NotFound,
                        Message = deleteResult.ErrorMessage
                    };
                    return Response<TDetailsDto>.UnprocessableEntityError(error);
                }

                var mappedEntity = Mapper.Map<TEntity, TDetailsDto>(
                    deleteResult.Data?.FirstOrDefault());

                return Response<TDetailsDto>.Success(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new Error()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return Response<TDetailsDto>.GatewayTimeoutError(error);
            }
        }

        protected IList<string> ValidateProperties<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return null;

            var validationResults = ValidateEntityProperties(entity);
            var hasValidationError = !Equals(validationResults, null) && validationResults.Any();
            if (hasValidationError)
                return validationResults.Select(item => item.ErrorMessage).ToList();

            return null;
        }

        private IList<ApiValidationResult> ValidateEntityProperties<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return null;

            var consolidatedValidationResults = new List<ApiValidationResult>();
            var entityProperties = entity.GetType().GetProperties();

            foreach (var propertyInfo in entityProperties)
            {
                // Recursion for object types properties
                var propertyObjectAttribute = propertyInfo.GetCustomAttribute(typeof(PropertyObjectAttribute));
                if (!Equals(propertyObjectAttribute, null))
                {
                    var propertyValue = propertyInfo.GetValue(entity);
                    var isPropertyArray = typeof(IEnumerable<object>).IsAssignableFrom(propertyInfo.PropertyType) ||
                        typeof(ICollection<object>).IsAssignableFrom(propertyInfo.PropertyType);
                    if (isPropertyArray && propertyValue != null)
                    {
                        var propertyValues = new List<object>(propertyValue as IEnumerable<object>);
                        propertyValues.ForEach(objectData =>
                        {
                            var objectValidationResults = ValidateEntityProperties(objectData);
                            if (!Equals(objectValidationResults, null))
                            {
                                consolidatedValidationResults.AddRange(objectValidationResults);
                            }
                        });
                    }
                    else
                    {
                        var objectValidationResults = ValidateEntityProperties(propertyValue);
                        if (!Equals(objectValidationResults, null))
                        {
                            consolidatedValidationResults.AddRange(objectValidationResults);
                        }
                    }
                    continue;
                }

                var validationResults = ApiValidationManager.InitializeFactories().ValidateProperty(entity, propertyInfo);
                consolidatedValidationResults.AddRange(validationResults);
            }
            return consolidatedValidationResults;
        }
    }
}
