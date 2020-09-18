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
            PositionUpdateDto>,
        IPositionService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public PositionService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
