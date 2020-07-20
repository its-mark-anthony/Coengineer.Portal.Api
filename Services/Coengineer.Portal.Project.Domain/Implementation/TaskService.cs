using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Domain
{
    public class TaskService
        : EntityServiceBase<ProjectDbContext,
            DataLayer.Task,
            ProjectTaskDto,
            ProjectTaskDto,
            ProjectTaskCreateDto,
            ProjectTaskUpdateDto>, ITaskService
    {
        private readonly ProjectDbContext _context;
        private readonly IMapper _mapper;

        public TaskService(
            ProjectDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
