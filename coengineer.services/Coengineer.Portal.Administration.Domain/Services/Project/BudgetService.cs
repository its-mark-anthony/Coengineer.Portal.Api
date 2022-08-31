using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Caching;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Domain
{
    public class BudgetService
        : EntityServiceBase<AdministrationDbContext>, IBudgetService
    {
        private readonly ICacheOperation _cacheOperation;
        private readonly IProjectBudgetListQuery _listQuery;
        private readonly IProjectBudgetSummaryQuery _summaryQuery;

        private readonly IProjectBudgetCreateCommand _createCommand;
        private readonly IProjectBudgetUpdateCommand _updateCommand;
        private readonly IProjectBudgetDeleteCommand _deleteCommand;
        private readonly IProjectBudgetCloneCommand _cloneCommand;
        private readonly IProjectBudgetSortCommand _sortCommand;

        public BudgetService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<BudgetService> logger,

            IProjectBudgetListQuery listQuery,
            IProjectBudgetSummaryQuery summaryQuery,

            IProjectBudgetCreateCommand createCommand,
            IProjectBudgetUpdateCommand updateCommand,
            IProjectBudgetDeleteCommand deleteCommand,
            IProjectBudgetCloneCommand cloneCommand,
            IProjectBudgetSortCommand sortCommand,
            ICacheOperation cacheOperation)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
            _summaryQuery = summaryQuery;
            _cacheOperation = cacheOperation;

            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deleteCommand = deleteCommand;
            _cloneCommand = cloneCommand;
            _sortCommand = sortCommand;
        }

        public async Task<Response<List<ProjectBudgetDto>>> GetBudgetsAsync(
            ProjectBudgetCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectBudgetListCriteria>(criteria);
                var budgets = await _listQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();

                // Create the tree structure of the budgets obtained
                var treeBuilder = new TreeBuilderCreator<ProjectBudget, ProjectBudgetDto>(
                    budget => ProjectBudgetMapping.MapToProjectBudgetDto(budget),
                    budget => !budget.ParentBudgetId.HasValue,
                    (parent, target) => parent.Id == target.ParentBudgetId,
                    (parent, child) => parent.Budgets.Add(child),
                    (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

                var budgetsTree = new TreeStructureDirector<ProjectBudget, ProjectBudgetDto>(treeBuilder)
                    .TransformTreeNodes(budgets)
                    .ToList();

                var totalCount = _listQuery.GetTotalCount();
                return Response<List<ProjectBudgetDto>>.Success(budgetsTree, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectBudgetDto>>.BadRequestError(
                    $"Error while retrieving project budgets.");
            }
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
                await _createCommand.ExecuteAsync(commandModel);
                var result = _createCommand.GetResult();

                var sortModel = new ProjectBudgetSortCommandModel() { BudgetId = result.Id };
                await _sortCommand.ExecuteAsync(sortModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                return Response<IdResponseDto>.Success(result);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project budget.");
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
                await _updateCommand.ExecuteAsync(commandModel);

                var sortModel = new ProjectBudgetSortCommandModel() { BudgetId = id };
                await _sortCommand.ExecuteAsync(sortModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                return Response<IdResponseDto>.Success(_updateCommand.GetResult());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating project budget with id {id}.");
            }
        }

        public async Task<Response<bool>> DeleteBudgetAsync(Guid id)
        {
            try
            {
                var commandModel = new ProjectBudgetDeleteCommandModel() { BudgetId = id };
                await _deleteCommand.ExecuteAsync(commandModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while delete project budget with id {id}.");
            }
        }

        public async Task<Response<ProjectBudgetSummaryDto>> GetBudgetSummaryAsync(Guid id)
        {
            try
            {
                var commandModel = new BaseCriteria() { Id = id };
                var summary = await Task.Run(() => _summaryQuery.GetQuery(commandModel).FirstOrDefault());

                return Response<ProjectBudgetSummaryDto>.Success(summary);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProjectBudgetSummaryDto>.BadRequestError(
                    $"Error while retrieving the summary with id {id}.");
            }
        }

        public async Task<Response<IdsResponseDto>> CloneBudgetsByProjectIdAsync(
            Guid cloneProjectId,
            Guid newProjectId)
        {
            try
            {
                var idsResult = new IdsResponseDto();
                var budgetResponse = await GetBudgetsAsync(
                    new ProjectBudgetCriteriaDto() { ProjectId = cloneProjectId });
                if (budgetResponse.Failed || budgetResponse.Data.IsNullOrEmpty())
                    return Response<IdsResponseDto>.Success(idsResult);

                var commandModel = new ProjectBudgetCloneSummaryCommandModel()
                {
                    ProjectId = newProjectId,
                    Budgets = Mapper.Map<List<ProjectBudgetCloneCommandModel>>(budgetResponse.Data)
                };
                await _cloneCommand.ExecuteAsync(commandModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                return Response<IdsResponseDto>.Success(_cloneCommand.GetResult());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdsResponseDto>.BadRequestError(
                    $"Error while creating project budgets.");
            }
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