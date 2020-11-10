using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService : IApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDetailsDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto>
    {
        Task<ServiceCollectionResponse<ApprovalPathItemDto>> GetApprovalPathItemsAsync(
            Guid approvalPathId,
            DbRequest request);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId,
            ApprovalPathItemCreateDto payload);

        Task<ServiceEntityResponse<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId,
            Guid approvalPathItemId);
    }
}
