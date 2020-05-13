using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeExpense
    {
        None = 0,
        BillableOnly = 1,
        BillableAndNonBillable = 2,
        NonBillable = 3
    }
}
