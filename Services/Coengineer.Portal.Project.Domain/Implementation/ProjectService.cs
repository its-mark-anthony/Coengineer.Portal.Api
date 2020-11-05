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
        private readonly ProjectDbContext _context;
        private readonly IMapper _mapper;

        public ProjectService(
            ProjectDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override async Task<ServiceEntityResponse<ProjectDetailsDto>> GetEntityAsync(Guid id)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var queryRequest = new GetProjectQuery(_context, criteria);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }

            return ResponseEntity(_mapper.Map<ProjectDetailsDto>(queryResult.Result));
        }

        public override async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(DbRequest request)
        {
            var queryRequest = new GetProjectsQuery(_context, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                var error = new ErrorBase() {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<ProjectDto>(error);
            }

            return ResponseCollection(_mapper.Map<List<ProjectDto>>(queryResult.Result), queryResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ProjectDetailsDto>> DeleteEntityAsync(Guid id)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var getQuery = new GetProjectQuery(_context, criteria);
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
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(_context, getResponse.Result);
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
            var query = new GetTasksQuery(_context, request, id);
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

            return ResponseCollection(_mapper.Map<List<ProjectTaskDto>>(response.Result), response.TotalCount);
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new ProjectTaskCriteria() { Id = taskId };
            var query = new GetTaskQuery(_context, criteria);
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

            return ResponseEntity(_mapper.Map<ProjectTaskDto>(response.Result));
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> SaveTaskAsync(Guid id, ProjectTaskSaveListDto tasksPayload)
        {
            var criteria = new ProjectCriteria() { Id = id };
            var queryRequest = new GetProjectQuery(_context, criteria);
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

            IEnumerable<DataLayer.Task> getAllTasks(IEnumerable<DataLayer.Task> tasks)
            {
                var allTasks = new List<DataLayer.Task>();
                foreach (var task in tasks)
                {
                    var subTasks = getAllTasks(task.Tasks);
                    allTasks.AddRange(subTasks);

                    task.Tasks = null;
                    allTasks.Add(task);
                }
                return allTasks;
            }

            var project = queryResult.Result;
            var existingTasks = getAllTasks(project.Tasks);
            if (!existingTasks.IsNullOrEmpty())
            {
                var deleteTasksRequest = new DeleteEntitiesCommand<DataLayer.Task>(_context, existingTasks.ToArray());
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

            var tasksForCreation = _mapper.Map<IEnumerable<DataLayer.Task>>(tasksPayload.Tasks);
            setupTasksProperties(1, id, tasksForCreation);

            var createTasksRequest = new CreateEntitiesCommand<DataLayer.Task>(_context, tasksForCreation.ToArray());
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

            var mappedEntities = Mapper.Map<IEnumerable<DataLayer.Task>, IEnumerable<ProjectTaskDto>>(createTasksResponse.Result);
            return ResponseCollection(mappedEntities.ToList(), mappedEntities.Count());
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId)
        {
            var criteria = new ProjectTaskCriteria() { Id = taskId };
            var getQuery = new GetTaskQuery(_context, criteria);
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
                return ResponseUnprocessableEntity<ProjectTaskDto>(Resource.GetString(CoreResource.EntityNotFound, taskId));

            foreach (var task in getResponse.Result.Tasks)
                    await DeleteTaskAsync(Guid.Empty, task.Id);

            getResponse.Result.Tasks = null;
            var forDeletions = new List<DataLayer.Task>() { getResponse.Result };
            forDeletions.AddRange(getResponse.Result.Tasks);
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Task>(_context, forDeletions.ToArray());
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
    }
}
