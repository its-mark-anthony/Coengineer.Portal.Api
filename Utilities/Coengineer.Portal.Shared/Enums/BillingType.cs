using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingType
    {
        None = 0,
        Billable = 1,
        NonBillable = 2
    }
}
