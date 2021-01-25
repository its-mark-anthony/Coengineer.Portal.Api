using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimeoffApprovalHistoryService
        : IEntityServiceBase<TimesheetDbContext,
            TimeoffApprovalHistory,
            TimeoffApprovalHistoryDto,
            TimeoffApprovalHistoryDetailsDto,
            TimeoffApprovalHistoryCreateDto,
            TimeoffApprovalHistoryUpdateDto,
            TimeoffApprovalHistoriesCriteria>
    {
    }
}
