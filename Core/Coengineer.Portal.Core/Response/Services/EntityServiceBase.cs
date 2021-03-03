using AutoMapper;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class EntityServiceBase<TDbContext, TDbEntity, TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria> :
        IEntityServiceBase<TDbContext, TDbEntity, TEntityDto, TEntityDetailsDto, TCreateDto, TUpdateDto, TCriteria>
        where TDbContext : DbContextBase
        where TDbEntity : DbEntityBase, new()
        where TEntityDto : EntityBaseDto, new()
        where TEntityDetailsDto : EntityBaseDto, new()
        where TCreateDto : class, new()
        where TUpdateDto : class, new()
        where TCriteria : class, ISearchCriteria, new()
    {
        protected TDbContext DbContext { get; }
        protected IMapper Mapper { get; }

        public EntityServiceBase(TDbContext dbContext, IMapper mapper)
        {
            DbContext = dbContext;
            Mapper = mapper;
        }

        /// <summary>
        /// Generates response entity based with 200 response code
        /// </summary>
        /// <param name="data">Data to be generated</param>
        public ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(TEntity data)
        {
            return ResponseEntity(ResponseStatusCode.Ok, data);
        }

        /// <summary>
        /// Generates response entity without status code
        /// </summary>
        /// <param name="statusCode">Status code to be provided</param>
        /// <param name="data">Data to be generated</param>
        public ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(ResponseStatusCode statusCode, TEntity data)
        {
            return new ServiceEntityResponse<TEntity>(statusCode, data);
        }

        /// <summary>
        /// Generates response collection entity with default 200 status code
        /// </summary>
        /// <param name="data">Collection data to be created</param>
        /// <param name="totalCount">Total records count of the entity</param>
        public ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(List<TEntity> data, int totalCount)
        {
            return ResponseCollection(ResponseStatusCode.Ok, data, totalCount);
        }

        /// <summary>
        /// Generates response empty collection entity with default 200 status code
        /// </summary>
        public ServiceCollectionResponse<TEntity> ResponseEmptyCollection<TEntity>()
        {
            return new ServiceCollectionResponse<TEntity>();
        }

        /// <summary>
        /// Generates response collection entity without status code
        /// </summary>
        /// <param name="statusCode">Status code to be set</param>
        /// <param name="data">Collection data to be created</param>
        /// <param name="totalCount">Total records count of the entity</param>
        public ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(ResponseStatusCode statusCode, List<TEntity> data, int totalCount)
        {
            return new ServiceCollectionResponse<TEntity>(statusCode, data, totalCount);
        }

        /// <summary>
        /// Generates response entity error with 500 status code
        /// </summary>
        /// <param name="errors">Errors to be provided</param>
        public ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(params ErrorBase[] errors)
        {
            return ResponseEntityError<TEntity>(ResponseStatusCode.InternalServerError, errors);
        }

        /// <summary>
        /// Generate response unprocessable entity with error message
        /// </summary>
        /// <param name="errorMessage">Error message provided</param>
        public ServiceEntityResponse<TEntity> ResponseUnprocessableEntity<TEntity>(string errorMessage)
        {
            var error = new ErrorBase()
            {
                Code = ErrorCode.UnprocessableEntity,
                Message = errorMessage
            };
            return ResponseEntityError<TEntity>(ResponseStatusCode.UnprocessableEntity, error);
        }

        /// <summary>
        /// Generate response unprocessable entities with error message
        /// </summary>
        /// <param name="errorMessage">Error message provided</param>
        public ServiceCollectionResponse<TEntity> ResponseUnprocessableEntities<TEntity>(string errorMessage)
        {
            var error = new ErrorBase()
            {
                Code = ErrorCode.UnprocessableEntity,
                Message = errorMessage
            };
            return ResponseCollectionError<TEntity>(ResponseStatusCode.UnprocessableEntity, error);
        }

        /// <summary>
        /// Generates response entity error without status code
        /// </summary>
        /// <param name="statusCode">Status code to be provided</param>
        /// <param name="errors">Errors to be provided</param>
        public ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            return new ServiceEntityResponse<TEntity>(statusCode, errors);
        }

        /// <summary>
        /// Generates response collection error with default 500 status code
        /// </summary>
        /// <param name="errors">Errors to be provided</param>
        public ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(params ErrorBase[] errors)
        {
            return ResponseCollectionError<TEntity>(ResponseStatusCode.InternalServerError, errors);
        }

        /// <summary>
        /// Generates response collection entity with status code
        /// </summary>
        /// <param name="statusCode">Status code to be set</param>
        /// <param name="errors">Errors to be provided</param>
        public ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            return new ServiceCollectionResponse<TEntity>(statusCode, errors);
        }

        /// <summary>
        /// Gets the entities based on request provided
        /// </summary>
        /// <param name="request">Request of the entity to be obtained</param>
        public virtual async Task<ServiceCollectionResponse<TEntityDto>> GetEntitiesAsync(DbRequest<TCriteria> request)
        {
            try
            {
                var queryRequest = new GetEntitiesQuery<TDbEntity, TCriteria>(DbContext, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.RetrieveAllError)
                    };
                    return ResponseCollectionError<TEntityDto>(error);
                }

                var mappedEntities = Mapper.Map<List<TEntityDto>>(queryResult.Result);
                return ResponseCollection(mappedEntities, queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<TEntityDto>(error);
            }
        }

        /// <summary>
        /// Gets the entity details
        /// </summary>
        /// <param name="id">Id of the entity to be obtained</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> GetEntityAsync(Guid id)
        {
            try
            {
                var request = new DbRequest<TCriteria>(new TCriteria() { Id = id });
                var queryRequest = new GetEntitiesQuery<TDbEntity, TCriteria>(DbContext, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                var mappedEntity = Mapper.Map<TDbEntity, TEntityDetailsDto>(queryResult.Result.FirstOrDefault());
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<TEntityDetailsDto>(error);
            }
        }

        /// <summary>
        /// Creates the entity based on the payload provided
        /// </summary>
        /// <param name="createEntity">Payload of the entity to be created</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> CreateEntityAsync(TCreateDto createEntity)
        {
            try
            {
                var validationErrors = ValidateProperties(createEntity);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return ResponseUnprocessableEntity<TEntityDetailsDto>(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                // Execute creation
                var createPayload = Mapper.Map<TDbEntity>(createEntity);
                var createRequest = new CreateEntitiesCommand<TDbEntity>(DbContext, createPayload);
                var createResult = await createRequest.ExecuteAsync();
                if (createResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.CreateEntityError)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                var mappedEntity = Mapper.Map<TDbEntity, TEntityDetailsDto>(createResult.Result.FirstOrDefault());
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<TEntityDetailsDto>(error);
            }
        }

        /// <summary>
        /// Updates the entity based on the data provided
        /// </summary>
        /// <param name="id">Id of the entity to be updated</param>
        /// <param name="updateEntity">Updated details of the entity</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> UpdateEntityAsync(Guid id, TUpdateDto updateEntity)
        {
            try
            {
                var validationErrors = ValidateProperties(updateEntity);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return ResponseUnprocessableEntity<TEntityDetailsDto>(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                // Get the entity details first
                var request = new DbRequest<TCriteria>(new TCriteria() { Id = id });
                var queryRequest = new GetEntitiesQuery<TDbEntity, TCriteria>(DbContext, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.UpdateEntityError, id)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                if (queryResult.Result.IsNullOrEmpty())
                    return ResponseUnprocessableEntity<TEntityDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                // Execute update entity
                var dbEntity = Mapper.Map(updateEntity, queryResult.Result.FirstOrDefault());
                var updateRequest = new UpdateEntitiesCommand<TDbEntity>(DbContext, dbEntity);
                var updateResult = await updateRequest.ExecuteAsync();
                if (updateResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(AdministrationResource.UserUpdateError)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                var mappedEntity = Mapper.Map<TDbEntity, TEntityDetailsDto>(dbEntity);
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<TEntityDetailsDto>(error);
            }
        }

        /// <summary>
        /// Deletes the entity based on its ID Provided
        /// </summary>
        /// <param name="id">Id of the entity target for deletion</param>
        public virtual async Task<ServiceEntityResponse<TEntityDetailsDto>> DeleteEntityAsync(Guid id)
        {
            try
            {
                // Get the entity details first
                var request = new DbRequest<TCriteria>(new TCriteria() { Id = id });
                var queryRequest = new GetEntitiesQuery<TDbEntity, TCriteria>(DbContext, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                if (queryResult.Result.IsNullOrEmpty())
                    return ResponseUnprocessableEntity<TEntityDetailsDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                // Execute deletion
                var deleteRequest = new DeleteEntitiesCommand<TDbEntity>(DbContext, queryResult.Result.FirstOrDefault());
                var deleteResult = await deleteRequest.ExecuteAsync();
                if (deleteResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DeleteEntityError, id)
                    };
                    return ResponseEntityError<TEntityDetailsDto>(error);
                }

                var mappedEntity = Mapper.Map<TDbEntity, TEntityDetailsDto>(queryResult.Result.FirstOrDefault());
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<TEntityDetailsDto>(error);
            }
        }

        /// <summary>
        /// Validates all the properties accross entity and throws UnProcessableException when failed
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be checked</typeparam>
        /// <param name="entity">Entity to be validated</param>
        protected IList<string> ValidateProperties<TEntity>(TEntity entity)
        {
            if (Equals(entity, null)) return null;

            var validationResults = ValidateEntityProperties(entity);
            var hasValidationError = !Equals(validationResults, null) && validationResults.Any();
            if (hasValidationError)
                return validationResults.Select(item => item.ErrorMessage).ToList();

            return null;
        }

        /// <summary>
        /// Validates Entity Properties and return the validation results
        /// </summary>
        /// <typeparam name="TEntity">Entity type to be checked</typeparam>
        /// <param name="entity">Entity to be validated</param>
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
