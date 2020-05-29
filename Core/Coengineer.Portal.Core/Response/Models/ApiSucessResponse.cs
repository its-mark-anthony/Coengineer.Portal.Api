using Newtonsoft.Json;

namespace Coengineer.Portal.Core
{
    public abstract class ApiSucessResponse<TData>
    {
        [JsonProperty(Order = 1)]
        public int StatusCode { get; set; }

        [JsonProperty(Order = 2)]
        public TData Data { get; set; }

        [JsonProperty(Order = 3)]
        public object Error { get; set; } = null;
    }
}
