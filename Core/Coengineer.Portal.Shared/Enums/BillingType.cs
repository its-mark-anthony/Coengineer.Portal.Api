using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingType
    {
        None = 0,
        FixedBid = 1,
        TimeAndMaterial = 2,
        NonBillable = 3
    }
}
