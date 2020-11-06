using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalPathService : IApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto>
    {
    }
}
