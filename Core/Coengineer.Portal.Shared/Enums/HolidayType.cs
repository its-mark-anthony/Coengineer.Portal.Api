using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum HolidayType
    {
        Public = 1,
        Bank = 2,
        School = 4,
        Authorities = 8,
        Optional = 16,
        Observance = 32
    }
}
