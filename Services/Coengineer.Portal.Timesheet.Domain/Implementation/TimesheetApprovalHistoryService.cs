using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetApprovalHistoryService
        : EntityServiceBase<TimesheetDbContext,
            TimesheetApprovalHistory,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoriesCriteria>, ITimesheetApprovalHistoryService
    {
        public TimesheetApprovalHistoryService(TimesheetDbContext context, IMapper mapper)
            : base(context, mapper)
        { }
    }
}
