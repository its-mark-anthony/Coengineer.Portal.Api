using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobType
    {
        None = 0,

        SubmitTimesheet,
        ReOpenTimesheet,
        RejectTimesheet,
        ApproveTimesheet,


        CreateTimeoff,
        UpdateTimeoff,
        CancelTimeoff,
        RejectTimeoff,
        ApproveTimeoff,
    }
}
