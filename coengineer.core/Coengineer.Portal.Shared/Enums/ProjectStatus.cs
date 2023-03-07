using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProjectStatus
    {
        None = 0,
        Open = 1,
        Closed = 2,
        WorkInProgress = 3,
    }
}
