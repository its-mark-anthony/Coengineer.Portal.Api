using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingType
    {
        None = 0,
        LumpSum = 1,
        TimeAndMaterials = 2,
        NonBillable = 3
    }
}
