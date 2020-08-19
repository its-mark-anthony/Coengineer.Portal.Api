using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DepartmentType
    {
        None = 0,
        Template,
        Custom
    }
}
