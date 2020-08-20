using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using System.Threading.Tasks;
using System;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Core.Properties;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectManagerService
        : EntityServiceBase<AdministrationDbContext,
            ProjectManager,
            ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto>, IProjectManagerService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public ProjectManagerService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override async Task<ServiceCollectionResponse<ProjectManagerDto>> GetEntitiesAsync(DbRequest request)
        {
            try
            {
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
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseCollectionError<ProjectManagerDto>(error);
            }
        }

        public override async Task<ServiceEntityResponse<ProjectManagerDetailsDto>> GetEntityAsync(Guid id)
        {
            try
            {
                var criteria = new ProjectManagerCriteria() { Id = id };
                var queryRequest = new GetProjectManagerQuery(DbContext, criteria);
                var queryResult = await queryRequest.ExecuteQueryAsync();
                if (queryResult.Failed)
                {
                    var error = new ErrorBase()
                    {
                        Code = ErrorCode.DatabaseError,
                        Message = Resource.GetString(CoreResource.RetrieveByIdError, id)
                    };
                    return ResponseEntityError<ProjectManagerDetailsDto>(error);
                }

                var mappedEntity = Mapper.Map<ProjectManager, ProjectManagerDetailsDto>(queryResult.Result);
                return ResponseEntity(mappedEntity);
            }
            catch (Exception ex)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.GatewayTimeout,
                    Message = ex.Message
                };
                return ResponseEntityError<ProjectManagerDetailsDto>(error);
            }
        }
    }
}
