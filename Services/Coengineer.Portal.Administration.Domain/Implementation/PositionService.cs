using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class PositionService
        : EntityServiceBase<AdministrationDbContext,
            Position,
            PositionDto,
            PositionDto,
            PositionCreateDto,
            PositionUpdateDto,
            PositionsCriteria>, IPositionService
    {
        public PositionService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
