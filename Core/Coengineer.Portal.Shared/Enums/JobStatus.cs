using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobStatus
    {
        None = 0,

        InProgress,
        Completed,
        Cancelled,
        Failed,
        TimedOut,
        SessionExpired
    }
}
