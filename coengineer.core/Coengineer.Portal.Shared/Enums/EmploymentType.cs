using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EmploymentType
    {
        None = 0,
        FullTime,
        PartTime,
        Casual,
        IndependentContractor,
    }
}
