using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IPositionService : IEntityServiceBase
    {
        Task<Response<List<PositionDto>>> GetPositionsAsync(
            Request<PositionsCriteria> request);
    }
}
