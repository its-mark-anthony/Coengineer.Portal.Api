using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PermissionCode
    {
        None = 0,
        RoleView,
        RoleEdit,
        RoleManage,

        TimesheetView,
        TimesheetEdit,
        TimesheetManage,

        ProjectView,
        ProjectEdit,
        ProjectManage,

        ReportView,
        ReportEdit,
        ReportManage,

        TimeOffView,
        TimeOffEdit,
        TimeOffManage,

        CompanyView,
        CompanyEdit,
        CompanyManage
    }
}
