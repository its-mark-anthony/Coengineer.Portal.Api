using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Domain.Services
{
    public class BudgetService 
        : EntityServiceBase<ProjectDbContext>, IBudgetService
    {
        public BudgetService(
            ProjectDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetProjectBudget(
            Guid id, Request<ProjectBudgetCriteria> request)
        {
            request.Criteria.ProjectId = id;
            var queryRequest = new GetProjectBudgetQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<ProjectBudgetDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<List<ProjectBudgetDto>>(queryResult.Data);
            return Response<List<ProjectBudgetDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProjectBudgetDto>> GetProjectBudget(
           Guid id, Guid projectBudgetId)
        {
            var request = new Request<ProjectBudgetCriteria>(
               new ProjectBudgetCriteria() 
               { 
                   ProjectId = id,
                   ProjectBudgetId = projectBudgetId
               });

            var queryRequest = new GetProjectBudgetQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(queryResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectBudgetDto>> CreateProjectBudgetAsync(Guid id,
            ProjectBudgetCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var entity = Mapper.Map<Budget>(createPayload);
            entity.ProjectId = id;

            var request = new CreateEntitiesCommand<Budget>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(response.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectBudgetDto>> UpdateProjectBudgetAsync(Guid id,
            Guid projectBudgetId,
            ProjectBudgetUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
            {
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));
            }

            var request = new Request<ProjectBudgetCriteria>(
                new ProjectBudgetCriteria() 
                {
                    ProjectId = id,
                    ProjectBudgetId = projectBudgetId
                });

            var queryRequest = new GetProjectBudgetQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, projectBudgetId));
            }

            // Delete Budget Entries
            var deleteResult = await DeleteBudgetEntriesByBudgetId(projectBudgetId);
            if (deleteResult.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(deleteResult.Errors.FirstOrDefault().Message);
            }

            var projectBudget = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, projectBudget);

            // Recreate Entries and Forecast
            foreach (var entry in projectBudget.BudgetEntries)
            {
                entry.Id = Guid.Empty;
                foreach (var forecast in entry.BudgetEntryForecast)
                {
                    forecast.Id = Guid.Empty;
                    forecast.BudgetEntryId = Guid.Empty;
                }
            }

            var updateRequest = new UpdateEntitiesCommand<Budget>(DbContext, projectBudget);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(response.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }

        public async Task<Response<ProjectBudgetDto>> DeleteProjectBudgetAsync(Guid id, Guid projectBudgetId)
        {
            var request = new Request<ProjectBudgetCriteria>(
                new ProjectBudgetCriteria()
                {
                    ProjectId = id,
                    ProjectBudgetId = projectBudgetId
                });

            var queryRequest = new GetProjectBudgetQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            }

            var deleteRequest = new DeleteEntitiesCommand<Budget>(DbContext, queryResult.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }

        public async Task<Response<List<BudgetEntryDto>>> DeleteBudgetEntriesByBudgetId(Guid projectBudgetId)
        {
            var request = new Request<BudgetEntryCriteria>(new BudgetEntryCriteria()
            {
                ProjectBudgetId = projectBudgetId
            });
            var getQuery = new GetBudgetEntriesQuery(DbContext, request);
            var queryResult = await getQuery.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<BudgetEntryDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            if (queryResult.Data.IsNullOrEmpty())
            {
                return Response<List<BudgetEntryDto>>.Success(new List<BudgetEntryDto>());
            }

            var deleteRequest = new DeleteEntitiesCommand<BudgetEntry>(DbContext, queryResult.Data.ToArray());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<List<BudgetEntryDto>>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<List<BudgetEntryDto>>(deleteResult.Data);
            return Response<List<BudgetEntryDto>>.Success(mappedEntity.ToList());
        }

    }
}
