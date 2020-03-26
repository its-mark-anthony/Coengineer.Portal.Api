using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TimesheetStatusCode
    {
        NotSubmitted = 0,
        WaitingForApproval = 1,
        Approved = 2,
        Reopened = 3
    }
}
