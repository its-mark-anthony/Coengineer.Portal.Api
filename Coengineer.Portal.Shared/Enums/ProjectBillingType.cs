using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProjectBillingType
    {
        FixedBid = 0,
        TimeAndMaterial = 1,
        NonBillable = 2
    }
}
