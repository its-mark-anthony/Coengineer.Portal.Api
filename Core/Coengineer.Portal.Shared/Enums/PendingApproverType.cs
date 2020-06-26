using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PendingApproverType
    {
        None = 0,
        Unknown = 1,
        Mine = 2
    }
}
