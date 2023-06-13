using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IAccountService : IEntityServiceBase, IRootService
    {
        Task<Response<UserDto>> CreateUserAsync(UserRequestDto userRequest);

        Task<Response<LoginDto>> LoginAsync(LoginRequestDto loginRequest);

        Task<Response<IdentityResultDto>> LogoutAsync();

        Task<Response<bool>> GenerateConfirmEmailAsync(GenerateConfirmEmailRequestDto request);

        Task<Response<IdentityResultDto>> ConfirmEmailAsync(ConfirmEmailRequestDto request);

        Task<Response<bool>> GenerateResetPasswordEmailAsync(GenerateResetPasswordEmailRequestDto request);

        Task<Response<IdentityResultDto>> ResetPasswordAsync(ResetPasswordRequestDto request);
    }
}
