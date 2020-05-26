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

        public async Task<ServiceEntityResponse<TaskDetailsDto>> GetTaskAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TaskDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<TaskDetailsDto>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TaskDetailsDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TaskDto>> GetTasksAsync(DbRequest request)
        {
            try
            {
                var queryRequest = new GetTasksQuery(_context, request);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TaskDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TaskDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TaskDto>(error);
            }
        }

        public async Task<ServiceCollectionResponse<TaskSimpleDto>> GetTasksByIdListAsync(IdListDto ids)
        {
            try
            {
                var queryRequest = new GetTasksByIdListQuery(ids.IdList, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseCollectionError<TaskSimpleDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<TaskSimpleDto>>(queryResult.Result), queryResult.TotalCount);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<TaskSimpleDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TaskDto>> CreateTaskAsync(TaskCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Task>(createEntity);
                var createRequest = new CreateTaskCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(ProjectResource.TaskCreationError) };
                    return ResponseEntityError<TaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<TaskDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TaskDto>> UpdateTaskAsync(Guid id, TaskUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TaskDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateTaskCommand(queryResult.Result, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(ProjectResource.TaskUpdateError) };
                    return ResponseEntityError<TaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<TaskDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TaskDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<TaskDto>> DeleteTaskAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetTaskQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(CoreResource.DatabaseIssue) };
                    return ResponseEntityError<TaskDto>(error);
                }

                var deleteRequest = new DeleteTaskCommand(queryResult.Result, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resource.GetString(ProjectResource.TaskDeletionError) };
                    return ResponseEntityError<TaskDto>(error);
                }

                return ResponseEntity(_mapper.Map<TaskDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<TaskDto>(error);
            }
        }
    }
}
