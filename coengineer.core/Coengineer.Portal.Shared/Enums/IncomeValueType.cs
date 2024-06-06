using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum IncomeValueType
    {
        None = 0,
        Forecast = 1,
        Invoiced = 2,
        PreviousYearForecast = 3,
    }
}
