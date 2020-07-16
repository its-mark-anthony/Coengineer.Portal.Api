using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project
{
    public interface IProjectService
        : IEntityServiceBase<ProjectDbContext,
            DataLayer.Project,
            ProjectDto,
            ProjectDetailsDto,
            ProjectCreateDto,
            ProjectUpdateDto>
    {
    }
}
