using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AutoMapper;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public abstract class EntityServiceBase<TDbContext> : IEntityServiceBase
        where TDbContext : DbContextBase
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
