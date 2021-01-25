using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimeoffApprovalHistoryService : EntityServiceBase<TimesheetDbContext,
        TimeoffApprovalHistory,
        TimeoffApprovalHistoryDto,
        TimeoffApprovalHistoryDetailsDto,
        TimeoffApprovalHistoryCreateDto,
        TimeoffApprovalHistoryUpdateDto,
        TimeoffApprovalHistoriesCriteria>, ITimeoffApprovalHistoryService
    {
        public TimeoffApprovalHistoryService(
            TimesheetDbContext context,
            IMapper mapper) : base(context, mapper) { }
    }
}
