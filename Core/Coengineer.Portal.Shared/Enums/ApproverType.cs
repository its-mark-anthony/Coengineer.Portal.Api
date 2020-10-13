using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApproverType
    {
        None = 0,
        Normal,
        Final,
        Bypass
    }
}
