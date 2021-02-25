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
    }
}
