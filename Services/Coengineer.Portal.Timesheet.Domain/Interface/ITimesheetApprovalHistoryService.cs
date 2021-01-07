using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetApprovalHistoryService :
        IEntityServiceBase<TimesheetDbContext,
            TimesheetApprovalHistory,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoriesCriteria>
    {
    }
}
