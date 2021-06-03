using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobType
    {
        None = 0,

        SaveTimesheet,
        SubmitTimesheet,
        ReOpenTimesheet,
        RejectTimesheet,
        ApproveTimesheet,


        CreateTimeoff,
        UpdateTimeoff,
        CancelTimeoff,
        RejectTimeoff,
        ApproveTimeoff,

        Approval
    }
}
