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
            try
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }
        }

        public override async Task<ServiceCollectionResponse<ProjectDto>> GetEntitiesAsync(DbRequest request)
        {
            try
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ProjectDto>(error);
            }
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
            var deleteRequest = new DeleteEntityCommand<DataLayer.Project>(_context, getResponse.Result);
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

            var mappedEntity = Mapper.Map<DataLayer.Project, ProjectDetailsDto>(deleteResult.Result);
            return ResponseEntity(mappedEntity);
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(Guid id, DbRequest request)
        {
            try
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(Guid id, Guid taskId)
        {
            try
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
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> CreateTaskAsync(Guid id, ProjectTaskCreateDto createPayload)
        {
            try
            {
                createPayload.ProjectId = createPayload.ParentTaskId.HasValue ? null : (Guid?)id;
                var entity = _mapper.Map<DataLayer.Task>(createPayload);
                var request = new CreateEntityCommand<DataLayer.Task>(_context, entity);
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

                return ResponseEntity(_mapper.Map<ProjectTaskDto>(response.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> UpdateTaskAsync(Guid id, Guid taskId, ProjectTaskUpdateDto updatePayload)
        {
            try
            {
                updatePayload.ProjectId = updatePayload.ParentTaskId.HasValue ? null : (Guid?)id;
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
                    return ResponseUnprocessableEntity<ProjectTaskDto>(Resource.GetString(CoreResource.EntityNotFound, id));

                // Execute update entity
                var task = Mapper.Map(updatePayload, getResponse.Result);
                var updateRequest = new UpdateEntityCommand<DataLayer.Task>(_context, task);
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

                var mappedEntity = _mapper.Map<DataLayer.Task, ProjectTaskDto>(updateResult.Result);
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(Guid id, Guid taskId)
        {
            try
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
                var deleteRequest = new DeleteEntityCommand<DataLayer.Task>(_context, getResponse.Result);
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

                var mappedEntity = Mapper.Map<DataLayer.Task, ProjectTaskDto>(deleteResult.Result);
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }
    }
}
