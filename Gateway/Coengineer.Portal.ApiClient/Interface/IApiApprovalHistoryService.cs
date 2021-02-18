using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalHistoryService : IApiClientFactoryBase<
        ApprovalHistoryDto,
        ApprovalHistoryDto,
        ApprovalHistoryCreateDto,
        ApprovalHistoryUpdateDto,
        ApprovalHistoriesCriteria>
    {
        Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Guid approverId,
            ModuleCode moduleCode);

        Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetLatestApprovalHistoriesAsync(
            IEnumerable<Guid> entityIds);
    }
}
