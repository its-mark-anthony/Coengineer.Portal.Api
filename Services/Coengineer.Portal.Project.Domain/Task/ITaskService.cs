using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Domain
{
    public interface ITaskService : IEntityService
    {
        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(DbRequest request);

        Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdListAsync(IdListDto ids);

        Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(Guid id);

        Task<ServiceEntityResponse<ProjectTaskDto>> CreateTaskAsync(ProjectTaskCreateDto createEntity);

        Task<ServiceEntityResponse<ProjectTaskDto>> UpdateTaskAsync(Guid id, ProjectTaskUpdateDto updateEntity);

        Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(Guid id);
    }
}
