using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Domain
{
    public class ProjectManagerService
        : EntityServiceBase<ProjectDbContext,
            ProjectManager,
            ProjectManagerDto,
            ProjectManagerDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto>, IProjectManagerService
    {
        private readonly ProjectDbContext _context;
        private readonly IMapper _mapper;

        public ProjectManagerService(
            ProjectDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
