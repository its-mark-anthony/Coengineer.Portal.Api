using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IPositionService
        : IEntityServiceBase<AdministrationDbContext,
            Position,
            PositionDto,
            PositionDto,
            PositionCreateDto,
            PositionUpdateDto,
            PositionsCriteria>
    {
    }
}
