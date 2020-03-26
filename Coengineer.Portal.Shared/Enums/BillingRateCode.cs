using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BillingRateCode
    {
        Hourly = 0,
        Daily = 1,
        MonthlyFixed = 2
    }
}
