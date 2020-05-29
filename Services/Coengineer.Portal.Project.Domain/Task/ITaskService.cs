using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Project.Domain
{
    public interface ITaskService : IEntityService
    {
        Task<ServiceCollectionResponse<TaskDto>> GetTasksAsync(DbRequest request);

        Task<ServiceCollectionResponse<TaskSimpleDto>> GetTasksByIdListAsync(IdListDto ids);

        Task<ServiceEntityResponse<TaskDetailsDto>> GetTaskAsync(Guid id);

        Task<ServiceEntityResponse<TaskDto>> CreateTaskAsync(TaskCreateDto createEntity);

        Task<ServiceEntityResponse<TaskDto>> UpdateTaskAsync(Guid id, TaskUpdateDto updateEntity);

        Task<ServiceEntityResponse<TaskDto>> DeleteTaskAsync(Guid id);
    }
}
