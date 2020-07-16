using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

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
