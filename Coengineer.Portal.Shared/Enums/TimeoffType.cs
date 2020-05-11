using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeoffType
    {
        PersonalOrSickLeave = 0,
        AnnualLeave = 1
    }
}
