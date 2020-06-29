using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project
{
    public class ProjectService : EntityService, IProjectService
    {
        private readonly ProjectDbContext _context;
        private readonly IMapper _mapper;

        public ProjectService(ProjectDbContext context,
                              IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetProjectQuery(id, _context);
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

        public async Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync(DbRequest request)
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

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> CreateProjectAsync(ProjectCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Project>(createEntity);
                var createRequest = new CreateProjectCommand(_context, payload);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.ProjectCreationError)
                    };
                    return ResponseEntityError<ProjectDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectDetailsDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto updateEntity)
        {
            try
            {
                var queryRequest = new GetProjectQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ProjectDetailsDto>(error);
                }

                _mapper.Map(updateEntity, queryResult.Result);
                var updateRequest = new UpdateProjectCommand(_context, queryResult.Result);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.ProjectUpdateError)
                    };
                    return ResponseEntityError<ProjectDetailsDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectDetailsDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> DeleteProjectAsync(Guid id)
        {
            try
            {
                var queryRequest = new GetProjectQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.DatabaseIssue)
                    };
                    return ResponseEntityError<ProjectDto>(error);
                }

                var deleteRequest = new DeleteProjectCommand(_context, queryResult.Result);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(ProjectResource.ProjectDeletionError)
                    };
                    return ResponseEntityError<ProjectDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectDto>(deleteResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDto>(error);
            }
        }
    }
}
