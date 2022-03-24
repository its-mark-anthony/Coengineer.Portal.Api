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
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.Domain
{
    public class BudgetService
        : EntityServiceBase<AdministrationDbContext>, IBudgetService
    {
        private readonly IListProjectBudgetQuery _listProjectBudgetQuery;

        private readonly IProjectBudgetCreateCommand _projectBudgetCreateCommand;
        private readonly IProjectBudgetUpdateCommand _projectBudgetUpdateCommand;

        public BudgetService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<BudgetService> logger,

            IListProjectBudgetQuery listProjectBudgetQuery,

            IProjectBudgetCreateCommand projectBudgetCreateCommand,
            IProjectBudgetUpdateCommand projectBudgetUpdateCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _listProjectBudgetQuery = listProjectBudgetQuery;
            _projectBudgetCreateCommand = projectBudgetCreateCommand;
            _projectBudgetUpdateCommand = projectBudgetUpdateCommand;
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetBudgetsAsync(
            ProjectBudgetCriteriaDto criteria)
        {
            var listCriteria = Mapper.Map<ListProjectBudgetQueryCriteria>(criteria);
            var budgets = await _listProjectBudgetQuery
                .GetQuery(listCriteria)
                .ToListAsync();

            // Create the tree structure of the budgets obtained
            var treeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                budget => Mapper.Map<ProjectBudgetDto>(budget),
                budget => !budget.ParentBudgetId.HasValue,
                (parent, target) => parent.Id == target.ParentBudgetId,
                (parent, child) => parent.Budgets.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var budgetsTree = new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(treeBuilder)
                .TransformTreeNodes(budgets)
                .ToList();

            var totalCount = _listProjectBudgetQuery.GetTotalCount();
            return Response<List<ProjectBudgetDto>>.Success(budgetsTree, totalCount);
        }

        public async Task<Response<IdResponseDto>> CreateBudgetAsync(
            Guid projectId,
            ProjectBudgetCreateDto create)
        {
            try
            {
                var validationErrors = ValidateProperties(create);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                            Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectBudgetCreateCommandModel>(create);
                commandModel.ProjectId = projectId;
                await _projectBudgetCreateCommand.ExecuteAsync(commandModel);

                return Response<IdResponseDto>.Success(_projectBudgetCreateCommand.GetResult());
            }
            catch (Exception ex)
            {
                var message = $"Error while creating project budget.";
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateBudgetAsync(
            Guid id,
            ProjectBudgetUpdateDto update)
        {
            try
            {
                var validationErrors = ValidateUpdatePayload(id, update);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                            Resource.GetString(CoreResource.UnprocessableEntityError));

                var commandModel = Mapper.Map<ProjectBudgetUpdateCommandModel>(update);
                commandModel.BudgetId = id;
                await _projectBudgetUpdateCommand.ExecuteAsync(commandModel);

                return Response<IdResponseDto>.Success(null);
            }
            catch
            {
                var message = $"Error while updating project budget with id {id}.";
                Logger.LogError(message);
                return Response<IdResponseDto>.BadRequestError(message);
            }
        }

        public async Task<Response<bool>> DeleteBudgetAsync(Guid id)
        {
            // Get the associated budgets
            var criteria = new ProjectBudgetCriteriaDto() { Id = id };
            var queryRequest = new GetBudgetsQuery(DbContext,
                new Request<ProjectBudgetCriteriaDto>(criteria));

            var queryResponse = await queryRequest.ExecuteQueryAsync();
            if (queryResponse.Failed)
                return Response<bool>
                    .DatabaseRequestError(queryResponse.ErrorMessage);

            var deleteRequest = new DeleteEntitiesCommand<ProjectBudget>(DbContext, queryResponse.Data.FirstOrDefault());
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
                return Response<bool>
                    .DatabaseRequestError(deleteResult.ErrorMessage);

            return Response<bool>.Success(true);
        }

        public async Task<Response<ProjectBudgetSummaryDto>> GetBudgetSummaryAsync(Guid id)
        {
            var queryRequest = new GetBudgetSummaryQuery(DbContext, id);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProjectBudgetSummaryDto>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            return Response<ProjectBudgetSummaryDto>.Success(queryResult.Data.FirstOrDefault());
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