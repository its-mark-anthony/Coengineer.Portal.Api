using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EntityType
    {
        None = 0,
        Administration,
        Project,
        Timesheet,
        Timeoff,
        User,
        Company,
        Department,
        Task,
        Report,
        Procurement,
        Invoice,
        ProcurementVendorInvoice,
    }
}
