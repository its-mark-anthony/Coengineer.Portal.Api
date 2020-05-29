using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeoffType
    {
        None = 0,
        PersonalOrSickLeave = 1,
        AnnualLeave = 2
    }
}
