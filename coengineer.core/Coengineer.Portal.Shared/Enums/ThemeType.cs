using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ThemeType
    {
        None = 0,
        Light,
        Dark,
    }
}
