using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetApprovalHistoryService :
        IEntityServiceBase<TimesheetsDbContext,
            TimesheetApprovalHistory,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoryCreateDto>
    {
    }
}
