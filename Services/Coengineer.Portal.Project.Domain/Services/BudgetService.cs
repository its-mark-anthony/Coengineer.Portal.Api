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
        private readonly ITaskService _taskService;

        public BudgetService(
            ProjectDbContext context,
            IMapper mapper,
            
            ITaskService taskService)
            : base(context, context.UserContext, mapper)
        {
            _taskService = taskService;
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

        public async Task<Response<ProjectBudgetDto>> CreateBudgetAsync(
            Guid projectId,
            ProjectBudgetCreateDto create)
        {
            // Validate properties
            var validationErrors = ValidateProperties(create);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            // Get Project Details
            var projectCriteria = new ProjectsCriteria()
            {
                Id = projectId,
                IncludeBudgets = true
            };
            var projectQuery = new GetProjectsQuery(DbContext, new Request<ProjectsCriteria>(projectCriteria));
            var projectResult = await projectQuery.ExecuteQueryAsync();
            if (projectResult.Failed)
                return Response<ProjectBudgetDto>.BadRequestError(projectResult.ErrorMessage);
            var projectDetails = projectResult.Data.FirstOrDefault();

            // Populate the entity and assign the associated parent task to it
            var toCreateBudget = Mapper.Map<Budget>(create);
            toCreateBudget.ProjectId = projectId;
            toCreateBudget.Code = GenerateBudgetCode(projectDetails);
            toCreateBudget.Task = Mapper.Map<DataLayer.Task>(toCreateBudget);

            if (toCreateBudget.ParentBudgetId.HasValue)
            {
                var budgetCriteria = new ProjectBudgetCriteria() { Id = toCreateBudget.ParentBudgetId.Value };
                var budgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(budgetCriteria));
                var budgetResult = await budgetQuery.ExecuteQueryAsync();
                if (budgetResult.Failed)
                    return Response<ProjectBudgetDto>.BadRequestError(budgetResult.ErrorMessage);

                var parentBudget = budgetResult.Data.FirstOrDefault();
                toCreateBudget.Task.ParentTaskId = parentBudget.TaskId.Value;
            }

            // Create the entity
            var budgetArray = new List<Budget>() { toCreateBudget }.ToArray();
            var createCommand = new CreateEntitiesCommand<Budget>(DbContext, budgetArray);
            var createResult = await createCommand.ExecuteAsync();
            if (createResult.Failed)
                return Response<ProjectBudgetDto>.BadRequestError(createResult.ErrorMessage);

            var mappedRecord = Mapper.Map<ProjectBudgetDto>(createResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedRecord);
        }

        public async Task<Response<ProjectBudgetDto>> UpdateBudgetAsync(
            Guid projectId,
            Guid budgetId,
            ProjectBudgetUpdateDto update)
        {
            // Validate properties
            var validationErrors = ValidateProperties(update);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            // Update the task associated with the parent budget
            var toUpdateBudget = Mapper.Map<Budget>(update);
            {
                var budgetCriteria = new ProjectBudgetCriteria() { Id = budgetId };
                var budgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(budgetCriteria));
                var budgetResult = await budgetQuery.ExecuteQueryAsync();
                if (budgetResult.Failed)
                    return Response<ProjectBudgetDto>.BadRequestError(budgetResult.ErrorMessage);

                var existingBudget = budgetResult.Data.FirstOrDefault();
                toUpdateBudget = Mapper.Map(toUpdateBudget, existingBudget);
                if (existingBudget.ParentBudgetId != update.ParentBudgetId && update.ParentBudgetId.HasValue)
                {
                    var parentBudgetCriteria = new ProjectBudgetCriteria() { Id = update.ParentBudgetId.Value };
                    var parentBudgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(parentBudgetCriteria));
                    var parentBudgetResult = await parentBudgetQuery.ExecuteQueryAsync();
                    if (parentBudgetResult.Failed)
                        return Response<ProjectBudgetDto>.BadRequestError(parentBudgetResult.ErrorMessage);

                    var parentBudget = parentBudgetResult.Data.FirstOrDefault();
                    var updatePayload = new ProjectTaskUpdateDto()
                    {
                        Code = parentBudget.Code,
                        ParentTaskId = parentBudget.TaskId
                    };
                    await _taskService.UpdateTaskAsync(
                        projectId, existingBudget.TaskId.Value, updatePayload);
                }
            }

            // Update the budget entity
            var budgetArray = new List<Budget>() { toUpdateBudget }.ToArray();
            var updateCommand = new UpdateEntitiesCommand<Budget>(DbContext, budgetArray);
            var updateResult = await updateCommand.ExecuteAsync();
            if (updateResult.Failed)
                return Response<ProjectBudgetDto>.BadRequestError(updateResult.ErrorMessage);

            var mappedRecord = Mapper.Map<ProjectBudgetDto>(updateResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedRecord);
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

        private string GenerateBudgetCode(DataLayer.Project project)
        {
            // TODO: Change to budget count instead
            var sequenceCode = project.Tasks.Count().ToString("D3");
            return $"{project.Code}-{sequenceCode}";
        }
    }
}