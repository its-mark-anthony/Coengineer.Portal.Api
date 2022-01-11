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
    public class TaskService
        : EntityServiceBase<ProjectDbContext>, ITaskService
    {
        public TaskService(
            ProjectDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<EntitySummaryResponseDto>> GetTaskIdsByProjects(EntitySummaryRequestDto request)
        {
            // Validate input parameter
            if (request.Ids.IsNullOrEmpty())
            {
                return Response<EntitySummaryResponseDto>.Success(null);
            }

            // Get all tasks
            var query = new GetTaskIdsQuery(DbContext, request.Ids.ToList());
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                return Response<EntitySummaryResponseDto>.DatabaseRequestError(response.ErrorMessage);
            }
            return Response<EntitySummaryResponseDto>.Success(response.Data?.FirstOrDefault());
        }

        public async Task<Response<List<ProjectTaskDto>>> GetTasksAsync(Request<TasksCriteria> request)
        {
            var response = await RetrieveTaskTreeByProjectId(request.Criteria.ProjectId.Value);
            if (response.Failed)
            {
                return Response<List<ProjectTaskDto>>.BadRequestError(response.Errors.ToArray());
            }

            var mappedEntities = Mapper.Map<List<ProjectTaskDto>>(response.Data);
            mappedEntities = mappedEntities
                .SortTree(
                    nameof(ProjectTaskDto.Tasks),
                    SortOrder.Ascending,
                    nameof(ProjectTaskDto.Name))
                .ToList();
            return Response<List<ProjectTaskDto>>.Success(mappedEntities, response.TotalCount);
        }

        public async Task<Response<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId)
        {
            var response = await RetrieveTaskTreeByProjectId(id);
            if (response.Failed)
            {
                return Response<ProjectTaskDto>.BadRequestError(response.Errors.ToArray());
            }

            var searchedTask = SearchTaskEntityFromTree(response.Data, taskId);
            if (Equals(searchedTask, null))
            {
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, taskId));
            }

            var mappedEntity = Mapper.Map<ProjectTaskDto>(searchedTask);
            mappedEntity.Tasks = mappedEntity.Tasks
                .SortTree(
                nameof(ProjectTaskDto.Tasks),
                SortOrder.Ascending,
                nameof(ProjectTaskDto.Name)).ToList();

            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectTaskDto>>> SaveTaskAsync(
            Guid id,
            ProjectTaskSaveListDto tasksPayload)
        {
            var deleteResult = await DeleteAllTaskByProjectId(id);
            if (deleteResult.Failed)
            {
                return Response<List<ProjectTaskDto>>.DatabaseRequestError(
                    deleteResult.Errors.FirstOrDefault().Message);
            }

            var tasksForCreation = Mapper.Map<IEnumerable<DataLayer.Task>>(tasksPayload.Tasks);
            SetupTasksProperties(1, id, tasksForCreation);

            var createTasksRequest = new CreateEntitiesCommand<DataLayer.Task>(
                DbContext, tasksForCreation.ToArray());
            var createTasksResponse = await createTasksRequest.ExecuteAsync();
            if (createTasksResponse.Failed || createTasksResponse.Data.IsNullOrEmpty())
            {
                return Response<List<ProjectTaskDto>>.DatabaseRequestError(createTasksResponse.Failed ?
                    createTasksResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
            }

            var mappedEntities = Mapper.Map<IEnumerable<DataLayer.Task>, IEnumerable<ProjectTaskDto>>(
                createTasksResponse.Data);
            return Response<List<ProjectTaskDto>>.Success(mappedEntities.ToList(), mappedEntities.Count());
        }

        public async Task<Response<List<ProjectTaskDto>>> DeleteAllTaskByProjectId (Guid id)
        {
            var queryResult = await RetrieveTaskTreeByProjectId(id);
            if (queryResult.Failed)
            {
                return Response<List<ProjectTaskDto>>.DatabaseRequestError(
                    queryResult.Errors.FirstOrDefault().Message);
            }

            var existingTasks = GetAllTasks(queryResult.Data);
            if (!existingTasks.IsNullOrEmpty())
            {
                var deleteTasksRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, existingTasks.ToArray());
                var deleteTasksResponse = await deleteTasksRequest.ExecuteAsync();
                if (deleteTasksResponse.Failed || deleteTasksResponse.Data.IsNullOrEmpty())
                {
                    return Response<List<ProjectTaskDto>>.DatabaseRequestError(deleteTasksResponse.Failed ?
                        deleteTasksResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
                }
            }

            return Response<List<ProjectTaskDto>>.Success(new List<ProjectTaskDto> ());
        }

        public async Task<Response<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId)
        {
            //Get Task from Project
            var getResponse = await RetrieveTaskTreeByProjectId(id);
            if (getResponse.Failed)
            {
                return Response<ProjectTaskDto>.BadRequestError(getResponse.Errors.ToArray());
            }

            var queryTask = SearchTaskEntityFromTree(getResponse.Data, taskId);
            var forDeletions = new List<DataLayer.Task>() { queryTask };
            forDeletions.AddRange(GetAllTasks(queryTask.Tasks));

            queryTask.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Task>(DbContext, forDeletions.ToArray());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ProjectTaskDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectTaskDto>> CreateTaskAsync(
            Guid id,
            ProjectTaskCreateDto createPayload)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            var entity = Mapper.Map<DataLayer.Task>(createPayload);
            entity.ProjectId = id;

            //Get Task from Project
            var getResponse = await RetrieveTaskTreeByProjectId(id);
            if (getResponse.Failed)
            {
                return Response<ProjectTaskDto>.BadRequestError(getResponse.Errors.ToArray());
            }

            var isEstimateHoursValid = ValidateEstimatedHours(getResponse.Data, entity);
            if (!isEstimateHoursValid)
            {
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                    Resource.GetString(ProjectResource.TaskEstimateHoursExceededError));
            }

            entity = SetTaskProperties(getResponse.Data, true, entity);
            var request = new CreateEntitiesCommand<DataLayer.Task>(
                DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ProjectTaskDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectTaskDto>(response.Data.FirstOrDefault());
            return Response<ProjectTaskDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            Guid taskId,
            ProjectTaskUpdateDto updatePayload)
        {
            // Validates all fields in the payload
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.DatabaseIssue));
            }

            //Get Task from Project
            var getResponse = await RetrieveTaskTreeByProjectId(id);
            if (getResponse.Failed)
            {
                return Response<ProjectTaskDto>.BadRequestError(getResponse.Errors.ToArray());
            }
            var taskList = getResponse.Data;

            // Get the target task to update
            var task = SearchTaskEntityFromTree(taskList, taskId);
            var orginalEstimateHours = task.EstimatedHours ?? 0M;
            var isGenerateOrderAndLevel = task.ParentTaskId != updatePayload.ParentTaskId;
            Mapper.Map(updatePayload, task);
            task.ProjectId = id;

            var isEstimateHoursValid = ValidateEstimatedHours(taskList, task, orginalEstimateHours);
            if (!isEstimateHoursValid)
            {
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                    Resource.GetString(ProjectResource.TaskEstimateHoursExceededError));
            }
            task = SetTaskProperties(taskList, isGenerateOrderAndLevel, task);

            var tasksForUpdate = new List<DataLayer.Task>();
            tasksForUpdate.AddRange(GetAllTasks(task.Tasks));
            task.Tasks = null;
            tasksForUpdate.Add(task);

            var updateRequest = new UpdateEntitiesCommand<DataLayer.Task>(
                DbContext, tasksForUpdate.ToArray());
            var updateResult = await updateRequest.ExecuteAsync();
            if (updateResult.Failed)
            {
                return Response<ProjectTaskDto>.DatabaseRequestError(updateResult.ErrorMessage);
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

        private DataLayer.Task SetTaskProperties(List<DataLayer.Task> taskTree,
            bool isAutoGenerateOrderAndLevel,
            DataLayer.Task task)
        {
            if (!isAutoGenerateOrderAndLevel) { return task; }

            var level = 1;
            var siblingTasks = taskTree ?? new List<DataLayer.Task>();
            if (task.ParentTaskId.HasValue)
            {
                var searchedTask = SearchTaskEntityFromTree(taskTree, task.ParentTaskId.Value);
                siblingTasks = searchedTask.Tasks?.ToList() ?? new List<DataLayer.Task>();
                level = searchedTask.Level.Value + 1;
            }

            var lastDisplayOrder = siblingTasks.Any() ? siblingTasks.Max(siblingTask => siblingTask.DisplayOrder) : 0;
            task.DisplayOrder = ++lastDisplayOrder;
            task.Level = level;

            SetSubTasksLevel(task);

            return task;
        }

        private void SetSubTasksLevel(DataLayer.Task task)
        {
            if (task.Tasks.IsNullOrEmpty()) { return; }
            foreach (var subTask in task.Tasks)
            {
                subTask.Level = task.Level + 1;
                SetSubTasksLevel(subTask);
            }
        }

        private void SetupTasksProperties(int level, Guid projectId, IEnumerable<DataLayer.Task> tasks)
        {
            var displayOrder = 0;
            foreach (var task in tasks)
            {
                task.ProjectId = projectId;
                task.DisplayOrder = ++displayOrder;
                task.Level = level;
                SetupTasksProperties(level + 1, projectId, task.Tasks);
            }
        }

        private ICollection<DataLayer.Task> ResetEntityIds(ICollection<DataLayer.Task> tasks, bool isMain = false)
        {
            foreach (var task in tasks)
            {
                task.Id = Guid.Empty;
                task.ProjectId = Guid.Empty;
                task.ParentTaskId = isMain ? null : (Guid?)Guid.Empty;
                task.Tasks = ResetEntityIds(task.Tasks);
            }
            return tasks;
        }

        private static bool ValidateEstimatedHours(List<DataLayer.Task> tasksTree, DataLayer.Task task, decimal originalEstimate = 0M)
        {
            var siblingTasks = new List<DataLayer.Task>();
            if (!task.ParentTaskId.HasValue || tasksTree.IsNullOrEmpty())
                return true;

            var parentTask = SearchTaskEntityFromTree(tasksTree, task.ParentTaskId.Value);
            var parentEstimateHours = parentTask.EstimatedHours ?? 0M;
            var siblingEstimateHours = parentTask.Tasks?.Sum(
                task => task.EstimatedHours ?? 0M) ?? 0;

            siblingEstimateHours -= originalEstimate;
            siblingEstimateHours += task.EstimatedHours ?? 0M;

            return parentEstimateHours >= siblingEstimateHours;
        }

        private static DataLayer.Task SearchTaskEntityFromTree(List<DataLayer.Task> entities, Guid taskId)
        {
            return TreeUtility.DeepItemSearch(
                entities,
                task => task.Tasks,
                task => task.Id == taskId);
        }

        private async Task<Response<List<DataLayer.Task>>> RetrieveTaskTreeByProjectId(Guid projectId)
        {
            var criteria = new TasksCriteria() { ProjectId = projectId };
            var getQuery = new GetTasksQuery(
                DbContext,
                new Request<TasksCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                return Response<List<DataLayer.Task>>.DatabaseRequestError(getResponse.ErrorMessage);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                return Response<List<DataLayer.Task>>.Success(new List<DataLayer.Task>());
            }

            var mappedEntity = TreeUtility.ConvertDataByLevel(getResponse.Data.ToList(),
                (task => task.Tasks),
                (task => task.ParentTaskId),
                 task => task.Level);

            return Response<List<DataLayer.Task>>.Success(mappedEntity.ToList());
        }
    }
}
