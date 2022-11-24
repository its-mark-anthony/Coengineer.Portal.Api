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
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectResourceService : EntityServiceBase<AdministrationDbContext>, IProjectResourceService
    {
        private readonly IProjectResourceListQuery _listQuery;
        private readonly IProjectResourceCreateCommand _createCommand;

        public ProjectResourceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProjectResourceService> logger,

            IProjectResourceListQuery listQuery,
            IProjectResourceCreateCommand createCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
            _createCommand = createCommand;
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

        public async Task<Response<IdResponseDto>> AssignProjectResourceAsync(
            Guid projectId,
            ProjectResourceAssignDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                await _createCommand.ExecuteAsync(new ProjectResourceCreateCommandModel
                {
                    ProjectId = projectId,
                    TaskId = payload.TaskId,
                    UserId = payload.UserId
                });

                var entityResult = _createCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while assigning project resource with user id: {payload.UserId}.");
            }
        }
    }
}