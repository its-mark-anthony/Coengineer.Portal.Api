using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PermissionCode
    {
        None = 0,
        TimesheetsManage,

        TimesheetEntryView,
        TimesheetEntryEdit,
        TimesheetEntryManage,

        TimesheetReportsView,
        TimesheetReportsEdit,
        TimesheetReportsManage,

        TimeOffView,
        TimeOffEdit,
        TimeOffManage
    }
}
