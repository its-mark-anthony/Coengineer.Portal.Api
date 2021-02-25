using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiJobService : IApiClientFactoryBase<
        JobDto,
        JobDto,
        JobSaveDto,
        JobSaveDto,
        JobsCriteria>
    {
        Task<ServiceEntityResponse<JobConnectionDto>> GetConnectionAsync();
    }
}
