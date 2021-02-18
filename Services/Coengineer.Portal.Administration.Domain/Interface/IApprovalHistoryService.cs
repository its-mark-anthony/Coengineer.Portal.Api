using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IApprovalHistoryService
        : IEntityServiceBase<AdministrationDbContext,
            ApprovalHistory,
            ApprovalHistoryDto,
            ApprovalHistoryDto,
            ApprovalHistoryCreateDto,
            ApprovalHistoryUpdateDto,
            ApprovalHistoriesCriteria>
    {
        Task<ServiceEntityResponse<ApprovalHistoryStatisticsDto>> GetApprovalStatisticsAsync(
            DbRequest<ApprovalHistoriesCriteria> request);

        Task<ServiceCollectionResponse<ApprovalHistoryDto>> GetLatestApprovalHistoriesAsync(
            DbRequest<ApprovalHistoriesCriteria> request);
    }
}
