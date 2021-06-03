using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiPositionService
        : IApiClientFactoryBase<
            PositionDto,
            PositionDto,
            PositionCreateDto, 
            PositionUpdateDto,
            PositionsCriteria>
    {
    }
}
