using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobType
    {
        None = 0,
        Approval,
        Attachment,
        ReportAttachment
    }
}
