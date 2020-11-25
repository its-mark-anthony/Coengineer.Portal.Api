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
        : EntityServiceBase<ProjectDbContext,
            DataLayer.Project,
            ProjectDto,
            ProjectDetailsDto,
            ProjectCreateDto,
            ProjectUpdateDto>, IProjectService
    {
        public ProjectService(
            ProjectDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public override async Task<ServiceEntityResponse<ProjectDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var queryRequest = new GetProjectQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectDetailsDto>(queryResult.Result));
        }

        public override async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(DbRequest request)
        {
            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<ProjectDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ProjectDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var getQuery = new GetProjectQuery(DbContext, criteria);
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

            if (getResponse.Result == null)
            {
                return ResponseUnprocessableEntity<ProjectDetailsDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            foreach (var task in getResponse.Result.Tasks)
                await DeleteTaskAsync(Guid.Empty, task.Id);

            getResponse.Result.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(DbContext, getResponse.Result);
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

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(Guid id, DbRequest request)
        {
            var query = new GetTasksQuery(DbContext, request, id);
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
            var criteria = new ProjectTaskCriteria() { Id = taskId };
            var query = new GetTaskQuery(DbContext, criteria);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }

            return ResponseEntity(Mapper.Map<ProjectTaskDto>(response.Result));
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var queryRequest = new GetProjectQuery(DbContext, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result == null)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }

            var project = queryResult.Result;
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

            void setupTasksProperties(int level, Guid? projectId, IEnumerable< DataLayer.Task> tasks) {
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
            var criteria = new ProjectTaskCriteria() { Id = taskId };
            var getQuery = new GetTaskQuery(DbContext, criteria);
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

            if (getResponse.Result == null)
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                    Resource.GetString(CoreResource.EntityNotFound, taskId));
            }

            var forDeletions = new List<DataLayer.Task>() { getResponse.Result };
            forDeletions.AddRange(GetAllTasks(getResponse.Result.Tasks));

            getResponse.Result.Tasks = null;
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
            entity = await SetTaskProperties(
                !createPayload.DisplayOrder.HasValue,
                !createPayload.Level.HasValue,
                entity);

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
            var criteria = new ProjectTaskCriteria() { Id = taskId };
            var getQuery = new GetTaskQuery(DbContext, criteria);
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

            if (getResponse.Result == null)
            {
                return ResponseUnprocessableEntity<ProjectTaskDto>(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // Execute update entity
            var task = Mapper.Map(updatePayload, getResponse.Result);
            task.ProjectId = updatePayload.ParentTaskId.HasValue ? null : (Guid?)id;
            task = await SetTaskProperties(
                !updatePayload.DisplayOrder.HasValue,
                !updatePayload.Level.HasValue,
                task);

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
            bool setDisplayOrder,
            bool setLevel,
            DataLayer.Task task)
        {
            if (!setDisplayOrder && !setLevel) { return task; }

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
                var criteria = new ProjectCriteria() { Id = task.ProjectId.Value };
                var queryRequest = new GetProjectQuery(DbContext, criteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && queryResult.Result != null)
                    siblingTasks = queryResult.Result.Tasks.ToList();
                level = 1;
            }
            else if (task.ParentTaskId.HasValue)
            {
                var criteria = new ProjectTaskCriteria() { Id = task.ParentTaskId.Value };
                var queryRequest = new GetTaskQuery(DbContext, criteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (!queryResult.Failed && queryResult.Result != null)
                {
                    siblingTasks = queryResult.Result.Tasks.ToList();
                    level = queryResult.Result.Level.Value + 1;
                }
            }

            var lastDisplayOrder = siblingTasks.Any() ? siblingTasks.Max(siblingTask => siblingTask.DisplayOrder) : 0;

            if (setDisplayOrder) { task.DisplayOrder = ++lastDisplayOrder; }
            if (setLevel) {
                task.Level = level;
                SetSubTasksLevel(task);
            }

            return task;
        }
    }
}
