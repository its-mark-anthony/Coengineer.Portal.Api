using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain
{
    public class TaskService : EntityService, ITaskService
    {
        private readonly ProjectDbContext _context;
        private readonly IMapper _mapper;

        public TaskService(ProjectDbContext context,
                              IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> GetTaskAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectTaskDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTasksQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ProjectTaskDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ProjectTaskDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdListAsync(IdListDto ids)
        {
            try
            {
                var queryRequest = new GetTasksByIdListQuery(ids.IdList, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseCollectionError<ProjectTaskDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ProjectTaskDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> CreateTaskAsync(ProjectTaskCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Task>(createEntity);
                var createRequest = new CreateTaskCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.TaskCreationError)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectTaskDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> UpdateTaskAsync(Guid id, ProjectTaskUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateTaskCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.TaskUpdateError)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectTaskDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectTaskDto>> DeleteTaskAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                var deleteRequest = new DeleteTaskCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.TaskDeletionError)
                    };
                    return ResponseEntityError<ProjectTaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectTaskDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectTaskDto>(error);
            }
        }
    }
}
