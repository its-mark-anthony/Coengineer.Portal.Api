using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingRate
    {
        None = 0,
        Hourly = 1,
        Daily = 2,
        MonthlyFixed = 3
    }
}
