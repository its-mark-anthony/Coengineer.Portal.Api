using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiPositionService : IApiClientBase
    {
        Task<Response<List<PositionDto>>> SearchPositionsAsync(
            PositionsCriteriaDto criteria,
            ApiRequester requester);
    }
}
