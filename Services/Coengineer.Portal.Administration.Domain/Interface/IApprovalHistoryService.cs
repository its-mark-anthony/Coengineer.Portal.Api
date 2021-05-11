using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalHistoryService : IEntityServiceBase
    {
        Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<List<ApprovalHistoryDto>>> GetLatestApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<List<EntityStatusDto>>> GetEntityStatusesAsync(
            Request<EntityStatusCriteria> request);
    }
}
