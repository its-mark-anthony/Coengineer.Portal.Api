using System.Text.Json.Serialization;

namespace Coengineer.Portal.Idp.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CommandStatus
    {
        Critical = -3,
        Error = -2,
        ValidationFailed = -1,

        Success = 0,
        InProgress = 1,
        Warning = 2
    }
}
