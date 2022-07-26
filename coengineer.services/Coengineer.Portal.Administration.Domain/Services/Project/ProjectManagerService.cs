using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectManagerService
        : EntityServiceBase<AdministrationDbContext>, IProjectManagerService
    {
        public ProjectManagerService(
            AdministrationDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper) { }

        public async Task<Response<List<ProjectManagerDto>>> GetProjectManagersAsync(
            Request<ProjectManagersCriteria> request)
        {
            request.Criteria.IncludeUser = true;
            request.Criteria.IncludeUserProjectManagers = true;

            var queryRequest = new GetProjectManagersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveAllError)
                };
                return Response<List<ProjectManagerDto>>.BadRequestError(error);
            }

            var mappedEntities = ProjectManagerMapping.MapToProjectManagerDtoList(queryResult.Data);
            return Response<List<ProjectManagerDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProjectManagerDetailsDto>> GetProjectManagerAsync(Guid id)
        {
            var request = new Request<ProjectManagersCriteria>(new ProjectManagersCriteria() {
                Id = id
            });
            var queryRequest = new GetProjectManagersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                };
                return Response<ProjectManagerDetailsDto>.BadRequestError(error);
            }

            var projectManager = queryResult.Data.FirstOrDefault();
            var mappedEntity = ProjectManagerMapping.MapToProjectManagerDetailsDto(projectManager);
            return Response<ProjectManagerDetailsDto>.Success(mappedEntity);
        }
    }
}
