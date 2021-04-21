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
        public ProjectService(
            ProjectDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
        }

        public async Task<Response<ProjectDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortProjects = true,
                SortTasks = true
            };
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
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectDto>>> GetEntitiesAsync(
            Request<ProjectsCriteria> request)
        {
            request.Criteria.IncludeTasks = true;
            request.Criteria.SortProjects = true;
            request.Criteria.SortTasks = true;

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
            return Response<List<ProjectDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProjectDetailsDto>> CreateEntityAsync(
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

            var entity = Mapper.Map<DataLayer.Project>(createPayload);
            var command = new CreateEntitiesCommand<DataLayer.Project>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ProjectDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(response.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDetailsDto>> UpdateEntityAsync(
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

            // Get the entity details first
            var request = new Request<ProjectsCriteria>(new ProjectsCriteria() { Id = id });
            var query = new GetProjectsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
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

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Data.FirstOrDefault());
            var command = new UpdateEntitiesCommand<DataLayer.Project>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return Response<ProjectDetailsDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(updateResponse.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true
            };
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

            var queryProject = getResponse.Data.FirstOrDefault();
            foreach (var task in queryProject.Tasks)
                await DeleteTaskAsync(Guid.Empty, task.Id);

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

        public async Task<Response<List<ProjectDto>>> GetProjectsUsingTasks(Request<ProjectsCriteria> request)
        {
            var projectIds = new List<Guid>();
            if (request.Criteria.TaskIds.IsNullOrEmpty())
            {
                return Response<List<ProjectDto>>.Success(new List<ProjectDto>(), 0);
            }

            foreach (var taskId in request.Criteria.TaskIds)
            {
                var parentId = await GetParentId(taskId);
                if (parentId.HasValue)
                    projectIds.Add(parentId.Value);
            }

            var projectCriteria = new ProjectsCriteria()
            {
                Ids = projectIds.Distinct(),
                IncludeTasks = true,
                SortTasks = true
            };
            var dbRequest = new Request<ProjectsCriteria>(projectCriteria);
            var query = new GetProjectsQuery(DbContext, dbRequest);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<ProjectDto>>.BadRequestError(error);
            }

            var projectDtos = Mapper.Map<List<ProjectDto>>(response.Data);
            return Response<List<ProjectDto>>.Success(projectDtos, projectDtos.Count);
        }

        public async Task<Response<ProjectDto>> CloneEntityAsync(Guid id, ProjectCloneDto payload)
        {
            var request = new Request<ProjectsCriteria>(new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true,
            });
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

        public async Task<Response<List<ProjectTaskDto>>> GetTasksAsync(
            Request<TasksCriteria> request)
        {
            request.Criteria.IncludeTasks = true;
            request.Criteria.SortTasks = true;

            var query = new GetTasksQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<ProjectTaskDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<ProjectTaskDto>>(response.Data);
            return Response<List<ProjectTaskDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new TasksCriteria()
            {
                Id = taskId,
                IncludeTasks = true,
                SortTasks = true
            };
            var query = new GetTasksQuery(DbContext, new Request<TasksCriteria>(criteria));
            var response = await query.ExecuteQueryAsync();
            if (response.Failed || response.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectTaskDto>(response.Data.FirstOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectTaskDto>>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true
            };
            var queryRequest = new GetProjectsQuery(DbContext, new Request<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.Failed ?
                        queryResult.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<ProjectTaskDto>>.BadRequestError(error);
            }

            var project = queryResult.Data.FirstOrDefault();
            var existingTasks = GetAllTasks(project.Tasks);
            if (!existingTasks.IsNullOrEmpty())
            {
                var deleteTasksRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, existingTasks.ToArray());
                var deleteTasksResponse = await deleteTasksRequest.ExecuteAsync();
                if (deleteTasksResponse.Failed || deleteTasksResponse.Data.IsNullOrEmpty())
                {
                    var error = new Error()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = deleteTasksResponse.Failed ?
                            deleteTasksResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return Response<List<ProjectTaskDto>>.BadRequestError(error);
                }
            }

            static void setupTasksProperties(int level, Guid? projectId, IEnumerable<DataLayer.Task> tasks)
            {
                var displayOrder = 0;
                foreach (var task in tasks)
                {
                    task.ProjectId = projectId;
                    task.DisplayOrder = ++displayOrder;
                    task.Level = level;
                    setupTasksProperties(level + 1, null, task.Tasks);
                }
            }

            var tasksForCreation = Mapper.Map<IEnumerable<DataLayer.Task>>(tasksPayload.Tasks);
            setupTasksProperties(1, id, tasksForCreation);

            var createTasksRequest = new CreateEntitiesCommand<DataLayer.Task>(DbContext, tasksForCreation.ToArray());
            var createTasksResponse = await createTasksRequest.ExecuteAsync();
            if (createTasksResponse.Failed || createTasksResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createTasksResponse.Failed ?
                        createTasksResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue)
                };
                return Response<List<ProjectTaskDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<IEnumerable<DataLayer.Task>, IEnumerable<ProjectTaskDto>>(
                createTasksResponse.Data);
            return Response<List<ProjectTaskDto>>.Success(mappedEntities.ToList(), mappedEntities.Count());
        }

        public async Task<Response<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new TasksCriteria()
            {
                Id = taskId,
                IncludeTasks = true,
                SortTasks = true
            };
            var getQuery = new GetTasksQuery(DbContext, new Request<TasksCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, taskId)
                };
                Response<ProjectTaskDto>.UnprocessableEntityError(error);
            }

            var queryTask = getResponse.Data.FirstOrDefault();
            var forDeletions = new List<DataLayer.Task>() { queryTask };
            forDeletions.AddRange(GetAllTasks(queryTask.Tasks));

            queryTask.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, forDeletions.ToArray());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = deleteResult.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectTaskDto>> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            var entity = Mapper.Map<DataLayer.Task>(createPayload);
            entity.ProjectId = createPayload.ParentTaskId.HasValue ? null : (Guid?)id;

            var isEstimateHoursValid = await ValidateEstimatedHours(entity);
            if (!isEstimateHoursValid)
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(ProjectResource.TaskEstimateHoursExceededError)
                };
                return Response<ProjectTaskDto>.UnprocessableEntityError(error);
            }

            entity = await SetTaskProperties(true, entity);
            var request = new CreateEntitiesCommand<DataLayer.Task>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<ProjectTaskDto>(response.Data.FirstOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            var criteria = new TasksCriteria() { Id = taskId, IncludeTasks = true, SortTasks = true };
            var getQuery = new GetTasksQuery(DbContext, new Request<TasksCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(CoreResource.EntityNotFound, id)
                };
                return Response<ProjectTaskDto>.UnprocessableEntityError(error);
            }

            // Execute update entity
            var task = getResponse.Data.FirstOrDefault();
            var orginalEstimateHours = task.EstimatedHours ?? 0M;
            var isGenerateOrderAndLevel = task.ParentTaskId != updatePayload.ParentTaskId;
            Mapper.Map(updatePayload, task);
            task.ProjectId = updatePayload.ParentTaskId.HasValue ? null : (Guid?)id;

            var isEstimateHoursValid = await ValidateEstimatedHours(task, orginalEstimateHours);
            if (!isEstimateHoursValid)
            {
                var error = new Error()
                {
                    Code = ErrorCode.UnprocessableEntity,
                    Message = Resource.GetString(ProjectResource.TaskEstimateHoursExceededError)
                };
                return Response<ProjectTaskDto>.UnprocessableEntityError(error);
            }
            task = await SetTaskProperties(isGenerateOrderAndLevel, task);

            var tasksForUpdate = new List<DataLayer.Task>();
            tasksForUpdate.AddRange(GetAllTasks(task.Tasks));
            task.Tasks = null;
            tasksForUpdate.Add(task);

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Task>(DbContext, tasksForUpdate.ToArray());
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResult.ErrorMessage
                };
                return Response<ProjectTaskDto>.BadRequestError(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(updateResult.Data.LastOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        private IEnumerable<DataLayer.Task> GetAllTasks(IEnumerable<DataLayer.Task> tasks)
        {
            var allTasks = new List<DataLayer.Task>();
            if (tasks.IsNullOrEmpty())
                return allTasks;

            foreach (var task in tasks)
            {
                var subTasks = GetAllTasks(task.Tasks);
                allTasks.AddRange(subTasks);

                task.Tasks = null;
                allTasks.Add(task);
            }
            return allTasks;
        }

        private async Task<DataLayer.Task> SetTaskProperties(
            bool isAutoGenerateOrderAndLevel,
            DataLayer.Task task)
        {
            if (!isAutoGenerateOrderAndLevel) { return task; }

            static void SetSubTasksLevel(DataLayer.Task task)
            {
                if (task.Tasks.IsNullOrEmpty()) { return; }
                foreach (var subTask in task.Tasks)
                {
                    subTask.Level = task.Level + 1;
                    SetSubTasksLevel(subTask);
                }
            };

            var level = 0;
            var siblingTasks = new List<DataLayer.Task>();
            if (task.ProjectId.HasValue)
            {
                var criteria = new ProjectsCriteria()
                {
                    Id = task.ProjectId.Value,
                    IncludeTasks = true,
                    SortTasks = true
                };
                var queryRequest = new GetProjectsQuery(DbContext, request: new Request<ProjectsCriteria>(criteria));
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && !queryResult.Data.IsNullOrEmpty())
                {
                    siblingTasks = queryResult.Data.FirstOrDefault().Tasks.ToList();
                    level = 1;
                }
            }
            else if (task.ParentTaskId.HasValue)
            {
                var criteria = new TasksCriteria()
                {
                    Id = task.ParentTaskId.Value,
                    IncludeTasks = true,
                    SortTasks = true
                };
                var queryRequest = new GetTasksQuery(DbContext, new Request<TasksCriteria>(criteria));
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && !queryResult.Data.IsNullOrEmpty())
                {
                    siblingTasks = queryResult.Data.FirstOrDefault().Tasks.ToList();
                    level = queryResult.Data.FirstOrDefault().Level.Value + 1;
                }
            }

            var lastDisplayOrder = siblingTasks.Any() ? siblingTasks.Max(siblingTask => siblingTask.DisplayOrder) : 0;
            task.DisplayOrder = ++lastDisplayOrder;
            task.Level = level;
            SetSubTasksLevel(task);

            return task;
        }

        private async Task<Guid?> GetParentId(Guid childId)
        {
            var taskCriteria = new TasksCriteria() { Id = childId };
            var request = new GetTasksQuery(DbContext, new Request<TasksCriteria>(taskCriteria));
            var response = await request.ExecuteQueryAsync();
            if (!response.Failed)
            {
                var childEntity = response.Data.FirstOrDefault();
                if (childEntity == null)
                    return null;

                if (!childEntity.ProjectId.HasValue)
                    return await GetParentId(childEntity.ParentTaskId.Value);
                else
                    return childEntity.ProjectId;
            }

            return null;
        }

        private IEnumerable<DataLayer.Task> ResetEntityIds(IEnumerable<DataLayer.Task> tasks, bool isMain = false)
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

        private async Task<bool> ValidateEstimatedHours(DataLayer.Task task, decimal originalEstimate = 0M)
        {
            var siblingTasks = new List<DataLayer.Task>();
            if (task.ProjectId.HasValue)
                return true;

            var criteria = new TasksCriteria()
            {
                Id = task.ParentTaskId.Value,
                IncludeTasks = true,
                SortTasks = true
            };
            var queryRequest = new GetTasksQuery(DbContext, new Request<TasksCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (!queryResult.Failed && !queryResult.Data.IsNullOrEmpty())
            {
                var parentTask = queryResult.Data.FirstOrDefault();
                var parentEstimateHours = parentTask.EstimatedHours ?? 0M;
                var siblingEstimateHours = parentTask.Tasks
                    .Sum(task => task.EstimatedHours ?? 0M);

                siblingEstimateHours -= originalEstimate;
                siblingEstimateHours += task.EstimatedHours ?? 0M;

                return parentEstimateHours >= siblingEstimateHours;
            }

            return true;
        }
    }
}
