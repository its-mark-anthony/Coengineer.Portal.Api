using System.Text.Json.Serialization;

namespace Coengineer.Portal.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PermissionCode
    {
        None = 0,

        ApproverView,
        ApproverEdit,

        ApprovalPathView,
        ApprovalPathEdit,

        RoleView,
        RoleEdit,
        RoleManage,

        UserView,
        UserEdit,
        UserManage,

        TimesheetView,
        TimesheetEdit,
        TimesheetManage,
        TimesheetViewOthers,
        TimesheetViewOtherUsers,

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
        CompanyManage,

        DepartmentView,
        DepartmentEdit,
        DepartmentManage,

        PositionView,
        PositionEdit,
        PositionManage,

        GeneralSettingManage,

        JobView,

        AttachmentView,
        AttachmentManage,

        InvoiceView,
        InvoiceEdit,
        InvoiceManage,

        ProcurementView,
        ProcurementManage,

        DeliveryView,
        DeliveryEdit,

        VendorView,
        VendorEdit,

        EngineeringDbAssetView,
        EngineeringDbAssetEdit,
        EngineeringDbAssetManage,

        EngineeringDbProjectView,
        EngineeringDbProjectEdit,
        EngineeringDbProjectManage,
    }
}
