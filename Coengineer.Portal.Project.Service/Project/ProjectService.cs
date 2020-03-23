using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Properties;

namespace Coengineer.Portal.Project.Service
{
    public class ProjectService : EntityService, IProjectService
    {
        private readonly ProjectsDbContext _context;
        private readonly IMapper _mapper;

        public ProjectService(ProjectsDbContext context,
                              IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceEntityResponse<ProjectDto>> CreateProject(ProjectCreateDto createEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Project>(createEntity);
                var createRequest = new CreateProjectCommand(payload, _context);
                var createResult = await createRequest.ExecuteAsync();

                if (createResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ProjectCreationError };
                    return ResponseEntityError<ProjectDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectDto>(createResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> DeleteProject(Guid id)
        {
            try
            {
                var deleteRequest = new DeleteProjectCommand(id, _context);
                var deleteResult = await deleteRequest.ExecuteAsync();

                if (deleteResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ProjectDeletionError };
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

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> GetProject(Guid id)
        {
            try
            {
                var queryRequest = new GetProjectQuery(id, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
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

        public async Task<ServiceCollectionResponse<ProjectDetailsDto>> GetProjects(DbRequest request)
        {
            try
            {
                var queryRequest = new GetProjectsQuery(request, _context);
                var queryResult = await queryRequest.ExecuteQueryAsync();

                if (queryResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.DatabaseIssue };
                    return ResponseCollectionError<ProjectDetailsDto>(error);
                }

                return ResponseCollection(_mapper.Map<List<ProjectDetailsDto>>(queryResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseCollectionError<ProjectDetailsDto>(error);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> UpdateProject(Guid id, ProjectUpdateDto updateEntity)
        {
            try
            {
                var payload = _mapper.Map<DataLayer.Project>(updateEntity);
                var updateRequest = new UpdateProjectCommand(id, _mapper, payload, _context);
                var updateResult = await updateRequest.ExecuteAsync();

                if (updateResult.Failed)
                {
                    var error = new ErrorBase() { Code = ErrorCode.DatabaseError, Message = Resources.ProjectUpdateError };
                    return ResponseEntityError<ProjectDto>(error);
                }

                return ResponseEntity(_mapper.Map<ProjectDto>(updateResult.Result));
            }
            catch (Exception ex)
            {
                var error = new ErrorBase() { Code = ErrorCode.GatewayTimeout, Message = ex.Message };
                return ResponseEntityError<ProjectDto>(error);
            }
        }
    }
}
