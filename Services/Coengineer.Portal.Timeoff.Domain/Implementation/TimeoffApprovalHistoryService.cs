using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Service
{
    public class TimeoffApprovalHistoryService : EntityServiceBase<TimeoffDbContext,
        TimeoffApprovalHistory,
        TimeoffApprovalHistoryDto,
        TimeoffApprovalHistoryDetailsDto,
        TimeoffApprovalHistoryCreateDto,
        TimeoffApprovalHistoryUpdateDto,
        TimeoffApprovalHistoriesCriteria>, ITimeoffApprovalHistoryService
    {
        public TimeoffApprovalHistoryService(
            TimeoffDbContext context,
            IMapper mapper) : base(context, mapper) { }
    }
}
