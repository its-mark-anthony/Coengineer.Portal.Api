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

namespace Coengineer.Portal.Project.Domain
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

        public async Task<Response<List<ProjectBudgetDto>>> GetBudgetsAsync(
            Request<ProjectBudgetCriteria> request)
        {
            var queryRequest = new GetBudgetsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProjectBudgetDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            // Create the tree structure of the budgets obtained
            var treeBuilder = new TreeBuilderCreator<Budget, ProjectBudgetDto>(
                budget => Mapper.Map<ProjectBudgetDto>(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child));

            var budgetTrees = new TreeStructureDirector<Budget, ProjectBudgetDto>(treeBuilder)
                .TransformTreeNodes(queryResult.Data.ToList())
                .ToList();

            return Response<List<ProjectBudgetDto>>.Success(budgetTrees, queryResult.TotalCount);
        }

        public async Task<Response<List<ProjectBudgetDto>>> SaveBudgetsAsync(
            Guid projectId,
            ProjectBudgetSaveDto update)
        {
            // TODO: Things need to consider
            // 1. Rate of children should follow the rate of parent

            // Validate properties prior sending for update
            var validationErrors = ValidateProperties(update);
            if (!validationErrors.IsNullOrEmpty())
                return Response<List<ProjectBudgetDto>>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            // Flatten tree payload
            var treeFlattener = new TreeFlattenerCreator<ProjectBudgetSaveItemDto, Budget>(
                budgetSave => Mapper.Map<Budget>(budgetSave),
                budgetSave => budgetSave.Budgets.Select(budget => budget).ToList());

            var flatRecords = new TreeStructureDirector<ProjectBudgetSaveItemDto, Budget>(treeFlattener)
                .TransformTreeNodes(update.Requests.ToList())
                .ToList();

            var toCreateRecords = flatRecords.Where(record => record.Id == Guid.Empty);
            if (toCreateRecords.Any())
            {
                var createCommand = new CreateEntitiesCommand<Budget>(DbContext, toCreateRecords.ToArray());
                var createResult = await createCommand.ExecuteAsync();
                if (createResult.Failed)
                    return Response<List<ProjectBudgetDto>>.BadRequestError(createResult.ErrorMessage);
            }

            var toUpdateRecords = flatRecords.Where(record => record.Id != Guid.Empty);
            if (toUpdateRecords.Any())
            {
                var updateCommand = new UpdateEntitiesCommand<Budget>(DbContext, toUpdateRecords.ToArray());
                var updateResult = await updateCommand.ExecuteAsync();
                if (updateResult.Failed)
                    return Response<List<ProjectBudgetDto>>.BadRequestError(updateResult.ErrorMessage);
            }

            // Get the budget from listing
            var criteria = new ProjectBudgetCriteria() { ProjectId = projectId };
            var queryRequest = await GetBudgetsAsync(new Request<ProjectBudgetCriteria>(criteria));
            if (queryRequest.Failed || queryRequest.Data.IsNullOrEmpty())
                return Response<List<ProjectBudgetDto>>.BadRequestError(queryRequest.Errors.ToArray());

            return Response<List<ProjectBudgetDto>>.Success(queryRequest.Data);
        }

        public async Task<Response<ProjectBudgetDto>> DeleteBudgetAsync(Guid id)
        {
            // Get the associated budgets
            var criteria = new ProjectBudgetCriteria() { Id = id };
            var queryRequest = new GetBudgetsQuery(DbContext,
                new Request<ProjectBudgetCriteria>(criteria));

            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return Response<ProjectBudgetDto>
                    .DatabaseRequestError(queryResponse.ErrorMessage);

            var deleteRequest = new DeleteEntitiesCommand<Budget>(DbContext, queryResponse.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectBudgetDto>
                    .DatabaseRequestError(deleteResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }
    }
}