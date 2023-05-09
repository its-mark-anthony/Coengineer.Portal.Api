using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CompanyCategoryType
    {
        None = 0,
        Coengineer,
        TrafficTech
    }
}
