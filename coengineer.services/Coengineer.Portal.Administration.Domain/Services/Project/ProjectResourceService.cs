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
        private readonly IProjectResourceAssignCommand _assignCommand;
        private readonly IProjectResourceDeleteCommand _deleteCommand;

        public ProjectResourceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProjectResourceService> logger,

            IProjectResourceListQuery listQuery,
            IProjectResourceCreateCommand createCommand,
            IProjectResourceAssignCommand assignCommand,
            IProjectResourceDeleteCommand deleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
            _createCommand = createCommand;
            _assignCommand = assignCommand;
            _deleteCommand = deleteCommand;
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
                    UserIds = payload.UserIds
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
                    $"Error while assigning project resource with user id: " +
                    $"{string.Join(",", payload.UserIds.ToArray())}.");
            }
        }

        public async Task<Response<bool>> RemoveProjectResourceAsync(
            Guid id,
            Guid projectId)
        {
            try
            {
                await _deleteCommand.ExecuteAsync(new ProjectResourceDeleteCommandModel
                {
                    ProjectResourceId = id,
                    ProjectId = projectId
                });
                var entityResult = _deleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while removing assignment of id {id} on project with id: {projectId}.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserOnProjectResourceByTaskIdsAsync(
            Guid userId,
            IEnumerable<Guid> taskIds)
        {
            try
            {
                await _assignCommand.ExecuteAsync(new ProjectResourceAssignCommandModel
                {
                    UserId = userId,
                    TaskIds = taskIds
                });

                var entityResult = _assignCommand.GetResult();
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
                    $"Error while assigning project resource with user id: " +
                    $"{string.Join(",", userId)}.");
            }
        }
    }
}