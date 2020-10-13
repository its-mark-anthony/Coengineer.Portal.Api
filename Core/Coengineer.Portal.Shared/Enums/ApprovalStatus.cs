using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApprovalStatus
    {
        None = 0,
        Submitted = 1,
        NotSubmitted = 2,
        WaitingForApproval = 3,
        Approved = 4,
        Reopened = 5,
        Cancelled = 6,
        Rejected = 7,
        ApprovedBypass = 8
    }
}
