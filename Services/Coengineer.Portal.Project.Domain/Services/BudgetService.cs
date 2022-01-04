using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Project.Domain.Services
{
    public class BudgetService 
        : EntityServiceBase<ProjectDbContext>, IBudgetService
    {
        private readonly IEventBus _eventBus;

        public BudgetService(
            ProjectDbContext context,
            IMapper mapper,
            IEventBus eventBus
            )
        : base(context, mapper)
        {
            _eventBus = eventBus;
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

            var entity = Mapper.Map<ProjectBudget>(createPayload);
            entity.ProjectId = id;

            var request = new CreateEntitiesCommand<ProjectBudget>(DbContext, entity);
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

            var projectBudget = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, projectBudget);

            var updateRequest = new UpdateEntitiesCommand<ProjectBudget>(DbContext, projectBudget);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
            {
                return Response<ProjectBudgetDto>.DatabaseRequestError(response.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(response.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }
    }
}
