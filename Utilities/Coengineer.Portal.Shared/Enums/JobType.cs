using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobType
    {
        Unknown = 0,
        Approval,
        Attachment,
        ReportAttachment
    }
}
