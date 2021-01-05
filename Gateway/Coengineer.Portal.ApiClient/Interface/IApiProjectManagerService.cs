using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectManagerService
        : IApiClientFactoryBase<
            ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto, 
            ProjectManagerUpdateDto,
            ProjectManagersCriteria>
    {
    }
}
