using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum InvoiceItemType
    {
        None = 0,
        ProjectBudget,
    }
}