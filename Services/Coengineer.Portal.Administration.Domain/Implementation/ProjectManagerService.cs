using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using System.Threading.Tasks;
using System;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Core.Properties;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectManagerService
        : EntityServiceBase<AdministrationDbContext,
            ProjectManager,
            ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto,
            ProjectManagersCriteria>, IProjectManagerService
    {
        public ProjectManagerService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }

        public override async Task<ServiceCollectionResponse<ProjectManagerDto>> GetEntitiesAsync(
            DbRequest<ProjectManagersCriteria> request)
        {
            request.Criteria.IncludeUser = true;
            request.Criteria.IncludeUserProjectManagers = true;

            var queryRequest = new GetProjectManagersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveAllError)
                };
                return ResponseCollectionError<ProjectManagerDto>(error);
            }

            var mappedEntities = Mapper.Map<List<ProjectManagerDto>>(queryResult.Result);
            return ResponseCollection(mappedEntities, queryResult.TotalCount);
        }

        public override async Task<ServiceEntityResponse<ProjectManagerDetailsDto>> GetEntityAsync(Guid id)
        {
            var request = new DbRequest<ProjectManagersCriteria>(new ProjectManagersCriteria() {
                Id = id
            });
            var queryRequest = new GetProjectManagersQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Result.IsNullOrEmpty())
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                };
                return ResponseEntityError<ProjectManagerDetailsDto>(error);
            }

            var projectManager = queryResult.Result.FirstOrDefault();
            var mappedEntity = Mapper.Map<ProjectManager, ProjectManagerDetailsDto>(projectManager);
            return ResponseEntity(mappedEntity);
        }
    }
}
