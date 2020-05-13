using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApprovalStatus
    {
        None = 0,
        NotSubmitted = 1,
        WaitingForApproval = 2,
        Approved = 3,
        Reopened = 4
    }
}
