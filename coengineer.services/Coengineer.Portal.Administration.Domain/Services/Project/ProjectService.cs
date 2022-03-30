using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectService
        : EntityServiceBase<AdministrationDbContext>, IProjectService
    {
        private IBudgetService _budgetService;

        public ProjectService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProjectService> logger,

            IBudgetService budgetService
            )
            : base(context, context.UserContext, mapper, logger)
        {
            _budgetService = budgetService;
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request)
        {
            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
                return Response<List<ProjectDto>>.DatabaseRequestError(queryResult.ErrorMessage);

            // Create the tree structure of the tasks obtained
            var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTaskDto>(
                task => Mapper.Map<ProjectTaskDto>(task),
                task => !task.ParentTaskId.HasValue,
                (parent, target) => parent.Id == target.ParentTaskId,
                (parent, child) => parent.Tasks.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var projectDtoList = new List<ProjectDto>();
            queryResult.Data.ToList().ForEach(project =>
            {
                var projectDto = Mapper.Map<ProjectDto>(project);
                projectDto.Tasks = new TreeStructureDirector<ProjectTask, ProjectTaskDto>(treeBuilder)
                    .TransformTreeNodes(project.Tasks.ToList())
                    .ToList();
                projectDtoList.Add(projectDto);
            });
            return Response<List<ProjectDto>>.Success(projectDtoList, queryResult.TotalCount);
        }

        public async Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria()
            {
                Id = id,
                IncludeBudgets = true,
                IncludeDurationMonths = true
            };
            var queryRequest = new GetProjectsQuery(
                DbContext,
                new Request<ProjectsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProjectDetailsDto>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(queryResult.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDetailsDto>> CreateProjectAsync(
            ProjectCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var response = await CreateEntityAsync<
                DataLayer.Project,
                ProjectCreateDto,
                ProjectDetailsDto>(createPayload);

            return response;
        }

        public async Task<Response<ProjectDetailsDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            // Execute update entity
            var response = await UpdateEntityAsync<
                DataLayer.Project,
                ProjectUpdateDto,
                ProjectsCriteria,
                ProjectDetailsDto>(id, updatePayload);

            return response;
        }

        public async Task<Response<ProjectDetailsDto>> DeleteProjectAsync(Guid id)
        {
            var criteria = new ProjectsCriteria() { Id = id };
            var getQuery = new GetProjectsQuery(
                DbContext,
                new Request<ProjectsCriteria>(criteria));
            var getResponse = await getQuery.ExecuteQueryAsync();
            if (getResponse.Failed)
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(getResponse.ErrorMessage);
            }

            if (getResponse.Data.IsNullOrEmpty())
            {
                return Response<ProjectDetailsDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var queryProject = getResponse.Data.FirstOrDefault();
            var deleteRequest = new DeleteEntitiesCommand<Project>(DbContext, queryProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<Project, ProjectDetailsDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectDetailsDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectDto>> CloneEntityAsync(Guid id, ProjectCloneDto payload)
        {
            var request = new Request<ProjectsCriteria>(new ProjectsCriteria() { Id = id });
            var query = new GetProjectsQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                return Response<ProjectDto>.DatabaseRequestError(response.ErrorMessage);
            }

            if (response.Data.IsNullOrEmpty())
            {
                return Response<ProjectDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            // At first Create Clone Project without Task
            var clonedProject = Mapper.Map(payload, response.Data.FirstOrDefault());
            clonedProject.Id = Guid.Empty;
            clonedProject.Tasks = null;

            var command = new CreateEntitiesCommand<Project>(
                DbContext, new[] { clonedProject });
            var createResponse = await command.ExecuteAsync();
            if (createResponse.Failed || createResponse.Data.IsNullOrEmpty())
            {
                return Response<ProjectDto>.DatabaseRequestError(createResponse.Failed ?
                        createResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
            }
            var mappedEntity = Mapper.Map<ProjectDto>(createResponse.Data.FirstOrDefault());

            // Then create the related Budgets/Task
            await _budgetService.CloneBudgetsByProjectIdAsync(id, mappedEntity.Id);

            return Response<ProjectDto>.Success(mappedEntity);
        }
    }
}