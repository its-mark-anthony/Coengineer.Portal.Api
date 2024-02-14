using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum InvoiceStatus
    {
        None = 0,
        Draft = 1,
        SubmittedToClient = 2,
        InProgress = 3,
        InvoiceRaised = 4,
        ReworkRequired = 5,
    }
}
