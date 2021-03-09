using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IEntityServiceBase
    {
        // Single entity
        ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(TEntity data);
        ServiceEntityResponse<TEntity> ResponseEntity<TEntity>(ResponseStatusCode statusCode, TEntity data);

        ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(params ErrorBase[] errors);
        ServiceEntityResponse<TEntity> ResponseEntityError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors);

        // Collection entities
        ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(List<TEntity> data, int totalCount);
        ServiceCollectionResponse<TEntity> ResponseCollection<TEntity>(ResponseStatusCode statusCode, List<TEntity> data, int totalCount);

        ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(params ErrorBase[] errors);
        ServiceCollectionResponse<TEntity> ResponseCollectionError<TEntity>(ResponseStatusCode statusCode, params ErrorBase[] errors);
    }
}
