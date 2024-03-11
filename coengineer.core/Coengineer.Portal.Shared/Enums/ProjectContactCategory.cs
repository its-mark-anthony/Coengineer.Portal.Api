using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProjectContactCategory
    {
        None = 0,
        Main = 1,
        Account = 2,
    }
}
