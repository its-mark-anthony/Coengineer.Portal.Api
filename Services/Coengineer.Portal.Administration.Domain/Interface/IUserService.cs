using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IUserService : IEntityServiceBase<
        AdministrationDbContext, 
        User, 
        UserDto, 
        UserDetailsDto, 
        UserCreateDto, 
        UserUpdateDto>
    {
        Task<ServiceEntityResponse<UserDetailsDto>> GetUserByEmail(string userEmail);

        Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync();
    }
}
