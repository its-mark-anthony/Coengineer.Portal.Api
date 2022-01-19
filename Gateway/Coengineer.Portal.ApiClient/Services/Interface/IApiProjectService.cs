using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiProjectService : IApiClientBase
    {
        Task<Response<ProjectDto>> CloneProjectAsync(
            Guid id,
            ProjectCloneDto payload,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<List<ProjectTaskDto>>> GetAllProjectTasksAsync(
            Guid id,
            TasksCriteria criteria);

        Task<Response<ProjectTaskDto>> GetProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<List<ProjectTaskDto>>> SaveProjectTasksAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload);

        Task<Response<ProjectTaskDto>> CreateProjectTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload);

        Task<Response<ProjectTaskDto>> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload);

        Task<Response<ProjectTaskDto>> DeleteProjectTaskAsync(
            Guid id,
            Guid taskId);

        Task<Response<EntitySummaryResponseDto>> SearchTaskIdsByProjects(
            EntitySummaryRequestDto request);

        Task<Response<List<ProjectDto>>> SearchProjectsAsync(
            ProjectsCriteria criteria,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<ProjectDetailsDto>> GetProjectAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured);

        Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto payload);

        Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto payload);

        Task<Response<ProjectDetailsDto>> DeleteProjectAsync(
            Guid id);

        //Task<Response<List<ProjectBudgetDto>>> GetProjectBudgetAsync(
        //   Guid id,
        //   ProjectBudgetCriteriaDto criteria);

        //Task<Response<ProjectBudgetDto>> GetProjectBudgetAsync(
        //   Guid id,
        //   Guid projectBudgetId);

        //Task<Response<ProjectBudgetDto>> CreateProjectBudgetAsync(
        //    Guid id,
        //    ProjectBudgetCreateDto createPayload);

        //Task<Response<ProjectBudgetDto>> UpdateProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId,
        //    ProjectBudgetUpdateDto updatePayload);

        //Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(
        //    Guid id,
        //    Guid projectBudgetId);
    }
}
