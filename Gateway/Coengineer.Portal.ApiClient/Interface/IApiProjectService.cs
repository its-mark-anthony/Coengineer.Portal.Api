using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService : IApiClientFactoryBase<
        ProjectDto,
        ProjectDetailsDto,
        ProjectCreateDto,
        ProjectUpdateDto>
    {
        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdsAsync(IdListDto ids);
    }
}
