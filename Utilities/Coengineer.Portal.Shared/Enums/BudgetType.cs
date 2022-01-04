using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BudgetType
    {
        None = 0,
        Labor,
        Material
    }
}
