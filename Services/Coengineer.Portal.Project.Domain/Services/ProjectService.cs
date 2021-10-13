using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain
{
    public class ProjectService
        : EntityServiceBase<ProjectDbContext>, IProjectService
    {
        private readonly ITaskService _taskService;

        public ProjectService(
            ProjectDbContext context,
            IMapper mapper,
            ITaskService taskService)
                : base(context, mapper)
        {
            _taskService = taskService;
        }

        public async Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria() { Id = id };
            var queryRequest = new GetProjectsQuery(DbContext, new Request<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ProjectDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(queryResult.Data.FirstOrDefault());
            mappedEntity = SortChildTasks(mappedEntity);

            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request)
        {
            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ProjectDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<ProjectDto>>(queryResult.Data);
            mappedEntities = SortChildTasks(mappedEntities);

            return Response<List<ProjectDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<ProjectDetailsDto>.UnprocessableEntityError(error);
            }

            return await CreateEntityAsync<
                DataLayer.Project,
                ProjectCreateDto,
                ProjectDetailsDto>(createPayload);
        }

        public async Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.UnprocessableEntityError)
                };
                return Response<ProjectDetailsDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            return await UpdateEntityAsync<
                DataLayer.Project,
                ProjectUpdateDto,
                ProjectsCriteria,
                ProjectDetailsDto>(id, updatePayload);
        }

        public async Task<Response<ProjectDetailsDto>> DeleteProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria() { Id = id };
            var getQuery = new GetProjectsQuery(DbContext, new Request<ProjectsCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ProjectDetailsDto>.BadRequestError(error);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ProjectDetailsDto>.UnprocessableEntityError(error);
            }

            // TODO: Improve this functionality, and use the deletion of range on tasks
            var queryProject = getResponse.Data.FirstOrDefault();
            foreach (var task in queryProject.Tasks)
                await _taskService.DeleteTaskAsync(Guid.Empty, task.Id);

            queryProject.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(DbContext, queryProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResult.ErrorMessage
                };
                return Response<ProjectDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Project, ProjectDetailsDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDto>> CloneEntityAsync(Guid id, ProjectCloneDto payload)
        {
            var request = new Request<ProjectsCriteria>(new ProjectsCriteria() { Id = id });
            var query = new GetProjectsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ProjectDto>.BadRequestError(error);
            }

            // Not Found
            if (response.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ProjectDto>.UnprocessableEntityError(error);
            }

            var sourceProject = response.Data.FirstOrDefault();
            var clonedProject = Mapper.Map(payload, sourceProject);

            clonedProject.Id = Guid.Empty;
            clonedProject.Tasks = ResetEntityIds(clonedProject.Tasks, true);

            var command = new CreateEntitiesCommand<DataLayer.Project>(DbContext, new[] { clonedProject });
            var createResponse = await command.ExecuteAsync();
            if (createResponse.Failed || createResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResponse.Failed ?
                        createResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<ProjectDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectDto>(createResponse.Data.FirstOrDefault());
            return Response<ProjectDto>.Success(mappedEntity);
        }

        private ICollection<DataLayer.Task> ResetEntityIds(ICollection<DataLayer.Task> tasks, bool isMain = false)
        {
            foreach (var task in tasks)
            {
                task.Id = Guid.Empty;
                task.ProjectId = isMain ? (Guid?)Guid.Empty : null;
                task.ParentTaskId = isMain ? null : (Guid?)Guid.Empty;
                task.Tasks = ResetEntityIds(task.Tasks);
            }
            return tasks;
        }

        private ProjectDetailsDto SortChildTasks(ProjectDetailsDto project)
        {
            project.Tasks = project.Tasks?.SortTree(
                    nameof(project.Tasks),
                    SortOrder.Ascending,
                    nameof(ProjectTaskDto.Name))?.ToList();
            return project;
        }

        private List<ProjectDto> SortChildTasks(List<ProjectDto> projects)
        {
            projects.ForEach(project =>
            {
                project = SortChildTasks(project);
            });
            return projects;
        }

        private ProjectDto SortChildTasks(ProjectDto project)
        {
            project.Tasks = project.Tasks?.SortTree(
                    nameof(project.Tasks),
                    SortOrder.Ascending,
                    nameof(ProjectTaskDto.Name))?.ToList();
            return project;
        }
    }
}
