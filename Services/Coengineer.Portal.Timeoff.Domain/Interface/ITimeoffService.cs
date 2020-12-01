using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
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
        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueSummaryAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetApprovalQueueAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(Guid approverId, DbRequest request, ApprovalPathSummaryListDto pathSummaryList);

        Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(DbRequest request);
    }
}
