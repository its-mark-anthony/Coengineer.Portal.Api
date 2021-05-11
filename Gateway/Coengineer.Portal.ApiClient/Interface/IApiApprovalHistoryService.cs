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
        Task<Response<ApprovalHistoryStatisticsDto>> SearchApprovalStatisticsAsync(
            Guid approverId,
            ModuleCode moduleCode);

        Task<Response<List<ApprovalHistoryDto>>> SearchLatestApprovalHistoriesAsync(
            IEnumerable<Guid> entityIds);

        Task<Response<List<EntityStatusDto>>> SearchEntityApprovalInformation(
            EntityStatusCriteria request);
    }
}
