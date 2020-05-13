using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingRate
    {
        Hourly = 0,
        Daily = 1,
        MonthlyFixed = 2
    }
}
