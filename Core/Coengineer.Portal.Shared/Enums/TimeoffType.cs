using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimeoffType
    {
        None = 0,
        AnnualLeave,
        PersonalOrSickLeave,
        TimeOffInLieu,
        LeaveWithoutPay,
        PublicHoliday,
        JuryDuty,
        CompassionateLeave
    }
}
