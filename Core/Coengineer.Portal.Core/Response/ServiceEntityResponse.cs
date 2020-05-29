using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ServiceEntityResponse<TEntity> : ServiceResponseBase
    {
        public ServiceEntityResponse()
        {
        }

        public ServiceEntityResponse(ResponseStatusCode statusCode, TEntity data)
        {
            StatusCode = statusCode;
            Data = data;
        }

        public ServiceEntityResponse(ResponseStatusCode statusCode, params ErrorBase[] errors)
        {
            StatusCode = statusCode;
            Errors.AddRange(errors);
        }

        public ServiceEntityResponse(TEntity data) : this(ResponseStatusCode.Ok, data)
        {
        }

        public ServiceEntityResponse(params ErrorBase[] errors) : this(ResponseStatusCode.InternalServerError, errors)
        {
        }

        public TEntity Data { get; set; }
    }
}
