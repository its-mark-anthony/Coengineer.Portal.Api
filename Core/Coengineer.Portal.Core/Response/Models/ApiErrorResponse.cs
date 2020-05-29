using System.Collections.Generic;
using Newtonsoft.Json;

namespace Coengineer.Portal.Core
{
    public abstract class ApiErrorResponse<TError>
    {
        [JsonProperty(Order = 1)]
        public int StatusCode { get; set; }

        [JsonProperty(Order = 2)]
        public object Data { get; set; } = null;

        [JsonProperty(Order = 3)]
        public IEnumerable<TError> Errors { get; set; }
    }
}
