using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalService : IApiClientBase
    {
        Task<Response<ApprovalStatusDto>> SearchApprovalStatusAsync(
            ApprovalStatusRequestDto request);
    }
}
