using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiJobService : IApiClientFactoryBase<
        JobDto,
        JobDto,
        JobSaveDto,
        JobSaveDto,
        JobsCriteria>
    {
        Task<Response<JobConnectionDto>> GetConnectionAsync();
    }
}
