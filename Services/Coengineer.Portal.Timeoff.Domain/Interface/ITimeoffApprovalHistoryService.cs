using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffApprovalHistoryService
        : IEntityServiceBase<TimeoffDbContext,
            TimeoffApprovalHistory,
            TimeoffApprovalHistoryDto,
            TimeoffApprovalHistoryDetailsDto,
            TimeoffApprovalHistoryCreateDto,
            TimeoffApprovalHistoryUpdateDto,
            TimeoffApprovalHistoriesCriteria>
    {
    }
}
