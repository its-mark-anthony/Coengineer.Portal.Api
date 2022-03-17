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

namespace Coengineer.Portal.Administration.Domain
{
    public class BudgetService
        : EntityServiceBase<AdministrationDbContext>, IBudgetService
    {
        private readonly ITaskService _taskService;

        public BudgetService(
            AdministrationDbContext context,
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
            var treeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                budget => Mapper.Map<ProjectBudgetDto>(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var budgetsTree = new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(treeBuilder)
                .TransformTreeNodes(queryResult.Data.ToList())
                .ToList();

            return Response<List<ProjectBudgetDto>>.Success(budgetsTree, queryResult.TotalCount);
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
            var toCreateBudget = Mapper.Map<ProjectBudget>(create);
            toCreateBudget.ProjectId = projectId;
            toCreateBudget.Code = GenerateBudgetCode(projectDetails);
            toCreateBudget.Task = Mapper.Map<ProjectTask>(toCreateBudget);

            if (toCreateBudget.ParentBudgetId.HasValue)
            {
                var budgetCriteria = new ProjectBudgetCriteria() { Id = toCreateBudget.ParentBudgetId.Value };
                var budgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(budgetCriteria));
                var budgetResult = await budgetQuery.ExecuteQueryAsync();
                if (budgetResult.Failed)
                    return Response<ProjectBudgetDto>.BadRequestError(budgetResult.ErrorMessage);

                var parentBudget = budgetResult.Data.FirstOrDefault();
                toCreateBudget.Task.ParentTaskId = parentBudget.Task.Id;
            }

            // Create the entity
            var budgetArray = new List<ProjectBudget>() { toCreateBudget }.ToArray();
            var createCommand = new CreateEntitiesCommand<ProjectBudget>(DbContext, budgetArray);
            var createResult = await createCommand.ExecuteAsync();
            if (createResult.Failed)
                return Response<ProjectBudgetDto>.BadRequestError(createResult.ErrorMessage);

            var mappedRecord = Mapper.Map<ProjectBudgetDto>(createResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedRecord);
        }

        public async Task<Response<ProjectBudgetDto>> UpdateBudgetAsync(
            Guid id,
            ProjectBudgetUpdateDto update)
        {
            // Validate properties
            var validationErrors = ValidateUpdatePayload(id, update);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectBudgetDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            // Update the parent task of the existing budget task
            // based on the parent budget information
            var budgetCriteria = new ProjectBudgetCriteria() { Id = id };
            var budgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(budgetCriteria));
            var budgetResult = await budgetQuery.ExecuteQueryAsync();
            if (budgetResult.Failed)
                return Response<ProjectBudgetDto>.BadRequestError(budgetResult.ErrorMessage);

            var existingBudget = budgetResult.Data.FirstOrDefault();
            ProjectBudget parentBudget = default;
            if (update.ParentBudgetId.HasValue)
            {
                var parentBudgetCriteria = new ProjectBudgetCriteria() { Id = update.ParentBudgetId.Value };
                var parentBudgetQuery = new GetBudgetsQuery(DbContext, new Request<ProjectBudgetCriteria>(parentBudgetCriteria));
                var parentBudgetResult = await parentBudgetQuery.ExecuteQueryAsync();
                if (parentBudgetResult.Succeeded && !parentBudgetResult.Data.IsNullOrEmpty())
                {
                    parentBudget = parentBudgetResult.Data.FirstOrDefault();
                }
            }

            var updateTaskPayload = new ProjectTaskUpdateDto()
            {
                Name = existingBudget.Name,
                Code = existingBudget.Code,
                ParentTaskId = parentBudget?.Task.Id,
                AllowTimeEntry = existingBudget.AllowTimeEntry
            };
            await _taskService.UpdateTaskAsync(
                existingBudget.Task.Id,
                updateTaskPayload);

            // Update the existing budget
            return await UpdateEntityAsync<ProjectBudget,
                ProjectBudgetUpdateDto,
                ProjectBudgetCriteria,
                ProjectBudgetDto>(id, update);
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

            var deleteRequest = new DeleteEntitiesCommand<ProjectBudget>(DbContext, queryResponse.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<ProjectBudgetDto>
                    .DatabaseRequestError(deleteResult.ErrorMessage);

            var mappedEntity = Mapper.Map<ProjectBudgetDto>(deleteResult.Data.FirstOrDefault());
            return Response<ProjectBudgetDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProjectBudgetSummaryDto>>> GetBudgetSummariesAsync(Request<ProjectBudgetCriteria> request)
        {
            var queryRequest = new GetBudgetSummaryQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProjectBudgetSummaryDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            var mappedRecord = Mapper.Map<List<ProjectBudgetSummaryDto>>(queryResult.Data);
            return Response<List<ProjectBudgetSummaryDto>>.Success(mappedRecord);
        }

        private string GenerateBudgetCode(Project project)
        {
            var maximumCodeGenerated = (!project.Tasks.IsNullOrEmpty()) ? project.Tasks
                .Select(task =>
                {
                    var splittedCode = task.Code?.Split("-");
                    return splittedCode?.Length > 1 ?
                        int.Parse(splittedCode[1]) :
                        project.Tasks.Count;
                }).Max() : 0;
            var nextTargetNo = maximumCodeGenerated + 1;
            var sequenceCode = nextTargetNo.ToString("D3");

            var projectCode = !string.IsNullOrWhiteSpace(project.Code) ?
                    project.Code :
                    project.Name?.Split("-")[0].Trim();
            return $"{projectCode}-{sequenceCode}";
        }

        private IList<string> ValidateUpdatePayload(Guid targetId, ProjectBudgetUpdateDto update)
        {
            var genericValidationErrors = ValidateProperties(update) ?? new List<string>();

            // Validate duplicate parent id
            if (update.ParentBudgetId.HasValue &&
                update.ParentBudgetId.Value.Equals(targetId))
            {
                genericValidationErrors.Add(Resource.GetString(CoreResource.ParentIdAssignError));
            }
            return genericValidationErrors;
        }
    }
}