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
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public class ProjectService
        : EntityServiceBase<EngineeringDbContext>, IProjectService
    {
        private readonly IProjectListQuery _projectListQuery;
        private readonly IProjectCreateCommand _createCommand;
        private readonly IProjectUpdateCommand _updateCommand;
        private readonly IProjectDeleteCommand _deleteCommand;

        public ProjectService(
            EngineeringDbContext context,
            IMapper mapper,
            ILogger<ProjectService> logger,
            IProjectListQuery projectListQuery,
            IProjectCreateCommand createCommand,
            IProjectUpdateCommand updateCommand,
            IProjectDeleteCommand deleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _projectListQuery = projectListQuery;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deleteCommand = deleteCommand;
        }

        public async Task<Response<List<EngineeringDbProjectDto>>> GetProjectsAsync(EngineeringDbProjectsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectCriteria>(criteria);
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
                    new ProjectCriteria { Id = id, IncludeDetails = true})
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

        public async Task<Response<IdResponseDto>> CreateProjectAsync(EngineeringDbProjectCreateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectCreateCommandModel>(payload);
                await _createCommand.ExecuteAsync(commandModel);

                var entityResult = _createCommand.GetResult();

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdatProjectAsync(
            Guid id,
            EngineeringDbProjectUpdateDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectUpdateCommandModel>(payload);
                commandModel.ProjectId = id;
                await _updateCommand.ExecuteAsync(commandModel);

                var entityResult = _updateCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating project with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            EngineeringDbProjectPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<Project>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching project with id: {id}.");
            }
        }

        public async Task<Response<bool>> DeleteProjectAsync(Guid id)
        {
            try
            {
                var commandModel = new ProjectDeleteCommandModel() { ProjectId = id };
                await _deleteCommand.ExecuteAsync(commandModel);

                return Response<bool>.Success(true);
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.Message);
                return Response<bool>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while deleting project with id: {id}.");
            }
        }
    }
}
