using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use EntityServiceBase instead", false)]
    public abstract class EntityService : IEntityService
    {
        public ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(TEntity data)
        {
            return ResponseEntity(ResponseStatusCode.Ok, data);
        }

        public ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(ResponseStatusCode statusCode, TEntity data)
        {
            return new ServiceEntityResponse<TEntity>(statusCode, data);
        }

        public ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(params ErrorBase[] errors)
        {
            return ResponseEntityError<TEntity>(ResponseStatusCode.InternalServerError, errors);
        }

        public ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            return new ServiceEntityResponse<TEntity>(statusCode, errors);
        }

        public ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(List<TEntity> data, int totalCount)
        {
            return ResponseCollection(ResponseStatusCode.Ok, data, totalCount);
        }

        public ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(ResponseStatusCode statusCode, List<TEntity> data, int totalCount)
        {
            return new ServiceCollectionResponse<TEntity>(statusCode, data, totalCount);
        }

        public ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(params ErrorBase[] errors)
        {
            return ResponseCollectionError<TEntity>(ResponseStatusCode.InternalServerError, errors);
        }

        public ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            return new ServiceCollectionResponse<TEntity>(statusCode, errors);
        }
    }
}
