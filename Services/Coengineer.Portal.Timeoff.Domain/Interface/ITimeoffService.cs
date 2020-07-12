using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffService
        : IEntityServiceBase<TimeoffDbContext,
            DataLayer.Timeoff,
            TimeoffDto,
            TimeoffDetailsDto,
            TimeoffCreateDto,
            TimeoffUpdateDto>
    {
        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAdminAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueSummaryAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRangeAsync(Guid userId, string dateFrom, string dateTo);

        Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(Guid approverId, DbRequest request, ApprovalPathSummaryListDto pathSummaryList);
    }
}
