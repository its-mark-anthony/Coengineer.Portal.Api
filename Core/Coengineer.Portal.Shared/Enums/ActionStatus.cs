using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ActionStatus
    {
        None = 0,
        Open = 1,
        InProgress = 2,
        Closed = 3,
        Cancelled = 4,
        InDispute = 5,
        NotApplicable = 6
    }
}
