using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingType
    {
        FixedBid = 0,
        TimeAndMaterial = 1,
        NonBillable = 2
    }
}
