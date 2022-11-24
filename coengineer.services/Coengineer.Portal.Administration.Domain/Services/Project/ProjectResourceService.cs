using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectResourceService : EntityServiceBase<AdministrationDbContext>, IProjectResourceService
    {
        private readonly IProjectResourceListQuery _listQuery;

        public ProjectResourceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProjectResourceService> logger,

            IProjectResourceListQuery listQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
        }

        public async Task<Response<List<ProjectResourceSummaryDto>>> GetProjectResourcesAsync(
            Guid projectId,
            ProjectResourceCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectResourceCriteria>(criteria);
                listCriteria.ProjectId = projectId;
                var resources = await Task.Run(() => _listQuery
                    .GetQuery(listCriteria)
                    .ToList());
                var totalCount = _listQuery.GetTotalCount();

                return Response<List<ProjectResourceSummaryDto>>.Success(resources, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectResourceSummaryDto>>.BadRequestError(
                    $"Error while retrieving project resources.");
            }
        }
    }
}