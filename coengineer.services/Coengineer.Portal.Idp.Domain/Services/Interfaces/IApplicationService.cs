using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public interface IApplicationService : IEntityServiceBase, IRootService
    {
        Task<Response<List<AuthApplicationDto>>> GetApplicationsAsync(AuthApplicationFilterDto filter);
    }
}
