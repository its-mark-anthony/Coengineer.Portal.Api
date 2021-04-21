using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalHistoryService : IEntityServiceBase
    {
        Task<Response<List<ApprovalHistoryDto>>> GetEntitiesAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<List<ApprovalHistoryDto>>> GetLatestApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request);

        Task<Response<List<EntityStatusDto>>> GetEntitiesStatusAsync(
            Request<EntityStatusCriteria> request);
    }
}
