using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum InvoiceStatus
    {
        None = 0,
        Draft = 1,
        Issued = 2,
        Superseded = 3,
        Paid = 4,
    }
}
