using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApprovalAction
    {
        None = 0,
        Draft = 1,
        Submit = 2,
        Approve = 3,
        Reopen = 4,
        Cancel = 5,
        Reject = 6
    }
}
