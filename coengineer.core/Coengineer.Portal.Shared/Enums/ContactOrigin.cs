using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ContactOrigin
    {
        None = 0,
        Invoice,
    }
}