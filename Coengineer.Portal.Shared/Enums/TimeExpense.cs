using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeExpense
    {
        BillableOnly = 0,
        BillableAndNonBillable = 1,
        NonBillable = 2
    }
}
