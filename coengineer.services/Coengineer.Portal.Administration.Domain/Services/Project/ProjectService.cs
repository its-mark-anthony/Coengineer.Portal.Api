using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectService
        : EntityServiceBase<AdministrationDbContext>, IProjectService
    {
        public ProjectService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request)
        {
            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
                return Response<List<ProjectDto>>.DatabaseRequestError(queryResult.ErrorMessage);

            // Create the tree structure of the tasks obtained
            var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTaskDto>(
                task => Mapper.Map<ProjectTaskDto>(task),
                task => !task.ParentTaskId.HasValue,
                (parent, target) => parent.Id == target.ParentTaskId,
                (parent, child) => parent.Tasks.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var projectDtoList = new List<ProjectDto>();
            queryResult.Data.ToList().ForEach(project =>
            {
                var projectDto = Mapper.Map<ProjectDto>(project);
                projectDto.Tasks = new TreeStructureDirector<ProjectTask, ProjectTaskDto>(treeBuilder)
                    .TransformTreeNodes(project.Tasks.ToList())
                    .ToList();
                projectDtoList.Add(projectDto);
            });
            return Response<List<ProjectDto>>.Success(projectDtoList, queryResult.TotalCount);
        }

        public async Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeBudgets = true,
                IncludeDurationMonths = true
            };
            var queryRequest = new GetProjectsQuery(
                DbContext,
                new Request<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProjectDetailsDto>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(queryResult.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var response = await CreateEntityAsync<
                DataLayer.Project,
                ProjectCreateDto,
                ProjectDetailsDto>(createPayload);

            return response;
        }

        public async Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Execute update entity
            var response = await UpdateEntityAsync<
                DataLayer.Project,
                ProjectUpdateDto,
                ProjectsCriteria,
                ProjectDetailsDto>(id, updatePayload);

            return response;
        }

        public async Task<Response<ProjectDetailsDto>> DeleteProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria() { Id = id };
            var getQuery = new GetProjectsQuery(
                DbContext,
                new Request<ProjectsCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(getResponse.ErrorMessage);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var queryProject = getResponse.Data.FirstOrDefault();
            queryProject.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(DbContext, queryProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<DataLayer.Project, ProjectDetailsDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDto>> CloneEntityAsync(Guid id, ProjectCloneDto payload)
        {
            // TODO(apascual): Need to update the clone functionality of the project since
            // we already move task into budget.
            var request = new Request<ProjectsCriteria>(new ProjectsCriteria() { Id = id });
            var query = new GetProjectsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                return Response<ProjectDto>.DatabaseRequestError(response.ErrorMessage);
            }

            if (response.Data.IsNullOrEmpty())
            {
                return Response<ProjectDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var sourceProject = response.Data.FirstOrDefault();
            var clonedTask = TreeUtility.ConvertDataByLevel(sourceProject.Tasks,
                (task => task.Tasks),
                (task => task.ParentTaskId),
                 task => task.DisplayOrder);

            var clonedProject = Mapper.Map(payload, sourceProject);

            // At first Create Clone Project without Task
            clonedProject.Id = Guid.Empty;
            clonedProject.Tasks = null;

            var command = new CreateEntitiesCommand<DataLayer.Project>(
                DbContext, new[] { clonedProject });
            var createResponse = await command.ExecuteAsync();
            if (createResponse.Failed || createResponse.Data.IsNullOrEmpty())
            {
                return Response<ProjectDto>.DatabaseRequestError(createResponse.Failed ?
                        createResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Then create the related Tasks
            if (!clonedTask.IsNullOrEmpty())
            {
                var newProject = createResponse.Data.FirstOrDefault();
                clonedTask = ResetEntityIds(clonedTask, newProject.Id);

                var taskSaveList = new ProjectTaskSaveListDto
                {
                    Tasks = Mapper.Map<List<ProjectTaskSaveDto>>(clonedTask)
                };

                //var saveResponse = await _taskService.SaveTaskAsync(newProject.Id, taskSaveList);
                //if (saveResponse.Failed)
                //{
                //    return Response<ProjectDto>.DatabaseRequestError(Resource.GetString(CoreResource.DatabaseIssue));
                //}
            }

            var mappedEntity = Mapper.Map<ProjectDto>(createResponse.Data.FirstOrDefault());
            return Response<ProjectDto>.Success(mappedEntity);
        }

        private ICollection<ProjectTask> ResetEntityIds(ICollection<ProjectTask> tasks, Guid projectId)
        {
            if (tasks.IsNullOrEmpty())
                return tasks;

            foreach (var task in tasks)
            {
                task.Id = Guid.Empty;
                task.ProjectId = projectId;
                task.ParentTaskId = task.ParentTaskId.HasValue ? (Guid?)Guid.Empty : null;
                task.Tasks = ResetEntityIds(task.Tasks, projectId);
            }
            return tasks;
        }
    }
}