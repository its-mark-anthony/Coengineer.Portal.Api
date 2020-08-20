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
    }
}
