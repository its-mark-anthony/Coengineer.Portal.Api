using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PaymentTermType
    {
        None = 0,
        FifteenDays = 1,
        ThirtyDays = 2,
        Quarterly = 3,
        Annual = 4
    }
}
