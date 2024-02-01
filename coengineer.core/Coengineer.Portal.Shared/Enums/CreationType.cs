using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CreationType
    {
        Manual = 0,
        Automatic = 1
    }
}
