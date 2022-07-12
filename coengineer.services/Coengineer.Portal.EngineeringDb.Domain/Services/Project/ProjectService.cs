using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class ProjectService
        : EntityServiceBase<EngineeringDbContext>, IProjectService
    {
        private readonly IProjectListQuery _projectListQuery;

        public ProjectService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<ProjectService> logger,
            IProjectListQuery projectListQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _projectListQuery = projectListQuery;
        }

        public async Task<Response<List<EngineeringDbProjectDto>>> GetProjectsAsync(EngineeringDbProjectsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<EngineeringDbProjectCriteria>(criteria);
                var projects = await _projectListQuery.GetQuery(listCriteria).ToListAsync();
                var totalCount = _projectListQuery.GetTotalCount();

                return Response<List<EngineeringDbProjectDto>>.Success(projects, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<EngineeringDbProjectDto>>.BadRequestError(
                    $"Error while retrieving projects.");
            }
        }

        public async Task<Response<EngineeringDbProjectDto>> GetProjectAsync(Guid id)
        {
            try
            {
                var project = await _projectListQuery.GetQuery(
                    new EngineeringDbProjectCriteria { Id = id, IncludeDetails = true})
                    .FirstOrDefaultAsync();

                return Response<EngineeringDbProjectDto>.Success(project);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<EngineeringDbProjectDto>.BadRequestError(
                    $"Error while retrieving project with id {id}.");
            }
        }
    }
}
