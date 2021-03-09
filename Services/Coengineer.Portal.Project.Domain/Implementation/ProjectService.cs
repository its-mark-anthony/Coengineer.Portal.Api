using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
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
            IMapper mapper,
            IEventBus eventBus)
                : base(context, mapper)
        {
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortProjects = true,
                SortTasks = true
            };
            var queryRequest = new GetProjectsQuery(DbContext, new DbRequest<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectDetailsDto>(queryResult.Result.FirstOrDefault()));
        }

        public async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(
            DbRequest<ProjectsCriteria> request)
        {
            request.Criteria.IncludeTasks = true;
            request.Criteria.SortProjects = true;
            request.Criteria.SortTasks = true;

            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ProjectDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> CreateEntityAsync(
            ProjectCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var entity = Mapper.Map<DataLayer.Project>(createPayload);
            var command = new CreateEntitiesCommand<DataLayer.Project>(DbContext, entity);
            var response = await command.ExecuteAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(response.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> UpdateEntityAsync(
            Guid id,
            ProjectUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectDetailsDto>(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Get the entity details first
            var request = new DbRequest<ProjectsCriteria>(new ProjectsCriteria() { Id = id });
            var query = new GetProjectsQuery(DbContext, request);
            var getResponse = await query.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = getResponse.ErrorMessage
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }
            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var dbEntity = Mapper.Map(updatePayload, getResponse.Result.FirstOrDefault());
            var command = new UpdateEntitiesCommand<DataLayer.Project>(DbContext, dbEntity);
            var updateResponse = await command.ExecuteAsync();
            if (updateResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = updateResponse.ErrorMessage
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(updateResponse.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true
            };
            var getQuery = new GetProjectsQuery(DbContext, new DbRequest<ProjectsCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var queryProject = getResponse.Result.FirstOrDefault();
            foreach (var task in queryProject.Tasks)
                await DeleteTaskAsync(Guid.Empty, task.Id);

            queryProject.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(DbContext, queryProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, id)
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Project, ProjectDetailsDto>(deleteResult.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesFromChild(DbRequest<ProjectsCriteria> request)
        {
            var projectIds = new List<Guid>();
            if (request.Criteria.TaskIds.IsNullOrEmpty())
                return ResponseCollection(new List<ProjectDto>(), 0);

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
            var dbRequest = new DbRequest<ProjectsCriteria>(projectCriteria);
            var query = new GetProjectsQuery(DbContext, dbRequest);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectDto>(error);
            }

            var projectDtos = Mapper.Map<List<ProjectDto>>(response.Result);
            return ResponseCollection(projectDtos, projectDtos.Count);
        }

        public async Task<ServiceEntityResponse<ProjectDto>> CloneEntityAsync(Guid id, ProjectCloneDto payload)
        {
            var request = new DbRequest<ProjectsCriteria>(new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true,
            });
            var query = new GetProjectsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDto>(error);
            }

            // Not Found
            if (response.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var sourceProject = response.Result.FirstOrDefault();
            var clonedProject = Mapper.Map(payload, sourceProject);

            clonedProject.Id = Guid.Empty;
            clonedProject.Tasks = ResetEntityIds(clonedProject.Tasks, true);

            var command = new CreateEntitiesCommand<DataLayer.Project>(DbContext, new[] { clonedProject });
            var createResponse = await command.ExecuteAsync();
            if (createResponse.Failed || createResponse.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectDto>(createResponse.Result.FirstOrDefault()));
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(
            DbRequest<TasksCriteria> request)
        {
            request.Criteria.IncludeTasks = true;
            request.Criteria.SortTasks = true;

            var query = new GetTasksQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ProjectTaskDto>>(response.Result), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new TasksCriteria()
            {
                Id = taskId,
                IncludeTasks = true,
                SortTasks = true
            };
            var query = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(criteria));
            var response = await query.ExecuteQueryAsync();
            if (response.Failed || response.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectTaskDto>(response.Result.FirstOrDefault()));
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeTasks = true,
                SortTasks = true
            };
            var queryRequest = new GetProjectsQuery(DbContext, new DbRequest<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }

            var project = queryResult.Result.FirstOrDefault();
            var existingTasks = GetAllTasks(project.Tasks);
            if (!existingTasks.IsNullOrEmpty())
            {
                var deleteTasksRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, existingTasks.ToArray());
                var deleteTasksResponse = await deleteTasksRequest.ExecuteAsync();
                if (deleteTasksResponse.Failed || deleteTasksResponse.Result.IsNullOrEmpty())
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ProjectTaskDto>(error);
                }
            }

            void setupTasksProperties(int level, Guid? projectId, IEnumerable<DataLayer.Task> tasks)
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
            if (createTasksResponse.Failed || createTasksResponse.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }

            var mappedEntities = Mapper.Map<IEnumerable<DataLayer.Task>, IEnumerable<ProjectTaskDto>>(
                createTasksResponse.Result);
            return ResponseCollection(mappedEntities.ToList(), mappedEntities.Count());
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new TasksCriteria()
            {
                Id = taskId,
                IncludeTasks = true,
                SortTasks = true
            };
            var getQuery = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                    Resource.GetString(CoreResource.EntityNotFound, taskId));
            }

            var queryTask = getResponse.Result.FirstOrDefault();
            var forDeletions = new List<DataLayer.Task>() { queryTask };
            forDeletions.AddRange(GetAllTasks(queryTask.Tasks));

            queryTask.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, forDeletions.ToArray());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DeleteEntityError, taskId)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(deleteResult.Result.FirstOrDefault());
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            var entity = Mapper.Map<DataLayer.Task>(createPayload);
            entity.ProjectId = createPayload.ParentTaskId.HasValue ? null : (Guid?)id;

            var isEstimateHoursValid = await ValidateEstimatedHours(entity);
            if (!isEstimateHoursValid)
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                       Resource.GetString(ProjectResource.TaskEstimateHoursExceededError));
            }

            entity = await SetTaskProperties(true, entity);

            var request = new CreateEntitiesCommand<DataLayer.Task>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.CreateEntityError)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectTaskDto>(response.Result.FirstOrDefault()));
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            var criteria = new TasksCriteria() { Id = taskId, IncludeTasks = true, SortTasks = true };
            var getQuery = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            if (getResponse.Result.IsNullOrEmpty())
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var task = getResponse.Result.FirstOrDefault();
            var orginalEstimateHours = task.EstimatedHours.HasValue ? task.EstimatedHours.Value : 0M;
            var isGenerateOrderAndLevel = task.ParentTaskId != updatePayload.ParentTaskId;
            Mapper.Map(updatePayload, task);
            task.ProjectId = updatePayload.ParentTaskId.HasValue ? null : (Guid?)id;

            var isEstimateHoursValid = await ValidateEstimatedHours(task, orginalEstimateHours);
            if (!isEstimateHoursValid)
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                       Resource.GetString(ProjectResource.TaskEstimateHoursExceededError));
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
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(AdministrationResource.UserUpdateError)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(updateResult.Result.LastOrDefault());
            return ResponseEntity(mappedEntity);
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

            void SetSubTasksLevel(DataLayer.Task task)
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
                var queryRequest = new GetProjectsQuery(DbContext, new DbRequest<ProjectsCriteria>(criteria));
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && !queryResult.Result.IsNullOrEmpty())
                {
                    siblingTasks = queryResult.Result.FirstOrDefault().Tasks.ToList();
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
                var queryRequest = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(criteria));
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && !queryResult.Result.IsNullOrEmpty())
                {
                    siblingTasks = queryResult.Result.FirstOrDefault().Tasks.ToList();
                    level = queryResult.Result.FirstOrDefault().Level.Value + 1;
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
            var request = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(taskCriteria));
            var response = await request.ExecuteQueryAsync();
            if (!response.Failed)
            {
                var childEntity = response.Result.FirstOrDefault();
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
            var queryRequest = new GetTasksQuery(DbContext, new DbRequest<TasksCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (!queryResult.Failed && !queryResult.Result.IsNullOrEmpty())
            {
                var parentTask = queryResult.Result.FirstOrDefault();
                var parentEstimateHours = parentTask.EstimatedHours.HasValue ? parentTask.EstimatedHours.Value : 0M;
                var siblingEstimateHours = parentTask.Tasks
                    .Sum(task => task.EstimatedHours.HasValue ? task.EstimatedHours.Value : 0M);

                siblingEstimateHours -= originalEstimate;
                siblingEstimateHours += task.EstimatedHours.HasValue ? task.EstimatedHours.Value : 0M;

                return parentEstimateHours >= siblingEstimateHours;
            }

            return true;
        }
    }

}
