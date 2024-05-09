using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AttachmentEntityType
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
        ProcurementDocket,
        ProcurementInvoice,
        Vendor,
        CompanyLogo,
    }
}
