using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetApprovalHistoryService
        : EntityServiceBase<TimesheetsDbContext,
            TimesheetApprovalHistory,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryDto,
            TimesheetApprovalHistoryCreateDto,
            TimesheetApprovalHistoryCreateDto>, ITimesheetApprovalHistoryService
    {
        public TimesheetApprovalHistoryService(TimesheetsDbContext context, IMapper mapper)
            : base(context, mapper)
        { }
    }
}
