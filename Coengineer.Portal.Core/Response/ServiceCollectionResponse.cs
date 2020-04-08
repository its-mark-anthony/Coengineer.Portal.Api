using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class ServiceCollectionResponse<TEntity> : ServiceResponseBase
    {
        public ServiceCollectionResponse()
        {
        }

        public ServiceCollectionResponse(ResponseStatusCode statusCode, List<TEntity> data)
        {
            StatusCode = statusCode;
            Data = data;
        }

        public ServiceCollectionResponse(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            StatusCode = statusCode;
            Errors.AddRange(errors);
        }

        public ServiceCollectionResponse(List<TEntity> data) : this(ResponseStatusCode.Ok, data)
        {
        }

        public ServiceCollectionResponse(params ErrorBase[] errors) : this(ResponseStatusCode.InternalServerError, errors)
        {
        }

        public List<TEntity> Data { get; set; } = new List<TEntity>();

        public long TotalCount { get; set; } = 0;

        public TEntity this[int index] => Data[index];
    }
}
