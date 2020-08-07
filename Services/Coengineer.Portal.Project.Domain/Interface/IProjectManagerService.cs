using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Domain
{
    public interface IProjectManagerService
        : IEntityServiceBase<ProjectDbContext,
            ProjectManager,
            ProjectManagerDto,
            ProjectManagerDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto>
    {

    }
}
