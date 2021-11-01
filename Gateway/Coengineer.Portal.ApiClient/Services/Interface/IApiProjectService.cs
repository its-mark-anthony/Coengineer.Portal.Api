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

        Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCriteriaDto criteria);

        Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId);

        Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload);

        Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload);

        Task<Response<List<ClientContractDto>>> GetClientContractAsync(
            Guid id,
            ClientContractCriteriaDto criteria);

        Task<Response<ClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId);

        Task<Response<ClientContractDto>> CreateClientContractAsync(
            Guid id,
            ClientContractCreateDto createPayload);

        Task<Response<ClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ClientContractUpdateDto updatePayload);
    }
}
