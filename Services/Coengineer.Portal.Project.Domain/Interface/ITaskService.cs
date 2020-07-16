using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Domain
{
    public interface ITaskService
        : IEntityServiceBase<ProjectDbContext,
            DataLayer.Task,
            ProjectTaskDto,
            ProjectTaskDto,
            ProjectTaskCreateDto,
            ProjectTaskUpdateDto>
    {
    }
}
