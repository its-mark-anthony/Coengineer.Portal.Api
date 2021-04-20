using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalHistoryService : IEntityServiceBase
    {
        Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetEntitiesAsync(
            DbRequest<ApprovalHistoriesCriteria> request);

        Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            DbRequest<ApprovalHistoriesCriteria> request);

        Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetLatestApprovalHistoriesAsync(
            DbRequest<ApprovalHistoriesCriteria> request);

        Task<ServiceCollectionResponse<EntityStatusDto>> GetEntitiesStatusAsync(
            DbRequest<EntityStatusCriteria> request);
    }
}
