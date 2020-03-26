using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProjectStatusCode
    {
        InProgress = 0,
        Archived = 1,
    }
}
