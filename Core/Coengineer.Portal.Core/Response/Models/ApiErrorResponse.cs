using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public abstract class ApiErrorResponse<TError>
    {
        public int StatusCode { get; set; }

        public object Data { get; set; } = null;

        public IEnumerable<TError> Errors { get; set; }
    }
}
