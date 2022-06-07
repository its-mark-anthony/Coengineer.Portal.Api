using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProcurementItemType
    {
        None = 0,
        ProjectBudget,
    }
}