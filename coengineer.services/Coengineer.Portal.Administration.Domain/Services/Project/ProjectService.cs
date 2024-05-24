using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Caching;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectService(
        AdministrationDbContext context,
        IMapper mapper,
        ILogger<ProjectService> logger,

        IProjectListQuery listQuery,
        IProjectCashflowQuery projectCashflowQuery,
        IProjectUtilisationQuery projectUtilisationQuery,
        IProjectRevenueQuery projectRevenueQuery,
        IProjectSummaryQuery projectSummaryQuery,
        IProjectUserFavoriteQuery projectUserFavoriteQuery,
        IProjectInvoiceSummaryQuery projectInvoiceSummaryQuery,
        IProjectIncomeSummaryQuery projectIncomeSummaryQuery,

        IProjectCreateCommand createCommand,
        IProjectUpdateCommand updateCommand,
        IProjectDeleteCommand deleteCommand,
        IProjectCloneCommand cloneCommand,
        IProjectUserFavoritesSaveCommand projectUserFavoritesSaveCommand,

        IClientQuery clientQuery,
        IClientCreateCommand clientCreateCommand,

        IBudgetService budgetService,
        IAttachmentService attachmentService,
        ICacheOperation cacheOperation)
        : EntityServiceBase<AdministrationDbContext>(context, context.UserContext, mapper, logger), IProjectService
    {
        private readonly ICacheOperation _cacheOperation = cacheOperation;
        private readonly IBudgetService _budgetService = budgetService;
        private readonly IAttachmentService _attachmentService = attachmentService;

        private readonly IProjectListQuery _listQuery = listQuery;
        private readonly IProjectCashflowQuery _projectCashflowQuery = projectCashflowQuery;
        private readonly IProjectUtilisationQuery _projectUtilisationQuery = projectUtilisationQuery;
        private readonly IProjectRevenueQuery _projectRevenueQuery = projectRevenueQuery;
        private readonly IProjectSummaryQuery _projectSummaryQuery = projectSummaryQuery;
        private readonly IProjectUserFavoriteQuery projectUserFavoriteQuery = projectUserFavoriteQuery;
        private readonly IProjectInvoiceSummaryQuery projectInvoiceSummaryQuery = projectInvoiceSummaryQuery;
        private readonly IProjectIncomeSummaryQuery projectIncomeSummaryQuery = projectIncomeSummaryQuery;

        private readonly IProjectCreateCommand _createCommand = createCommand;
        private readonly IProjectUpdateCommand _updateCommand = updateCommand;
        private readonly IProjectDeleteCommand _deleteCommand = deleteCommand;
        private readonly IProjectCloneCommand _cloneCommand = cloneCommand;
        private readonly IProjectUserFavoritesSaveCommand projectUserFavoritesSaveCommand = projectUserFavoritesSaveCommand;

        private readonly IClientQuery clientQuery = clientQuery;
        private readonly IClientCreateCommand clientCreateCommand = clientCreateCommand;

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            ProjectsCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectListCriteria>(criteria);

                if (UserContext.HasAccessOnAllProjects())
                    listCriteria.ShowAllByTenant = true;

                var projects = _listQuery
                    .GetQuery(listCriteria)
                    .Cast<ProjectDto>()
                    .ToList();

                // Sort by logged in user favorite list
                if (!projects.IsNullOrEmpty())
                {
                    var projectUserFavorite = await projectUserFavoriteQuery
                        .GetQuery(new ProjectUserFavoriteQueryFilter { UserId = UserContext.UserId })
                        .ToListAsync();

                    if (!projectUserFavorite.IsNullOrEmpty())
                    {
                        projects = projects
                            .OrderBy(entity => projectUserFavorite
                                .Any(favorite => favorite.ProjectId == entity.Id) ? false : true)
                            .ToList();
                    }
                }

                var totalCount = _listQuery.GetTotalCount();
                return Response<List<ProjectDto>>.Success(projects, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving projects.");
                return Response<List<ProjectDto>>.BadRequestError(
                    $"Error while retrieving projects.");
            }
        }

        public async Task<Response<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            try
            {
                var projectDetails = _listQuery
                    .GetQuery(new ProjectListCriteria() {
                        Id = id,
                        ShowAllByTenant = true,
                        ShowAllProjects = true
                    })
                    .FirstOrDefault();
                if (projectDetails == null)
                    return Response<ProjectDetailsDto>.UnprocessableEntityError(
                        $"Error while retrieving project with id: {id}. Please try again.");

                return Response<ProjectDetailsDto>.Success(projectDetails);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project with id: {id}.");
                return Response<ProjectDetailsDto>.BadRequestError(
                    $"Error while retrieving project with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateProjectAsync(
            ProjectCreateDto createPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(createPayload);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                var commandModel = Mapper.Map<ProjectCreateCommandModel>(createPayload);
                await _createCommand.ExecuteAsync(commandModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                var entityResult = _createCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating project.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating project.");
            }
        }

        public async Task<Response<IdResponseDto>> UpdateProjectAsync(
            Guid id,
            ProjectUpdateDto updatePayload)
        {
            try
            {
                var validationErrors = ValidateProperties(updatePayload);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                // Execute update entity
                var commandModel = Mapper.Map<ProjectUpdateCommandModel>(updatePayload);
                commandModel.ProjectId = id;
                await _updateCommand.ExecuteAsync(commandModel);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                var entityResult = _updateCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while updating project with id: {id}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while updating project with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> PatchProjectAsync(
            Guid id,
            ProjectPatchDto patchPayload)
        {
            try
            {
                var validationErrors = ValidateProperties(patchPayload);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                // Check for duplicate name and code
                if (!string.IsNullOrEmpty(patchPayload.Name) || !string.IsNullOrEmpty(patchPayload.Code))
                {
                    var projectsResponse = await GetProjectsAsync(new ProjectsCriteriaDto
                    {
                        Name = patchPayload.Name,
                        Code = patchPayload.Code,
                        ShowAllProjects = true,
                        ShowAllByTenant = true,
                    });

                    if (projectsResponse.Succeeded)
                    {
                        var exists = projectsResponse.Data.Any(p => p.Id != id &&
                            p.Name == patchPayload.Name &&
                            p.Code == patchPayload.Code);
                        if (exists)
                        {
                            return Response<IdResponseDto>.UnprocessableEntityError($"Project with name: {patchPayload.Name} " +
                                $"and code: {patchPayload.Code} already exists.");
                        }
                    }
                }

                if (patchPayload.ApprovalPath != null)
                    await _updateCommand.UpdateApprovalPathAsync(id, patchPayload.ApprovalPath.ApprovalPathId);

                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);
                var patchResult = await ApplyPatchAsync<Project>(id, patchPayload);

                // User Favorites
                if (patchPayload.IsStarred.HasValue)
                    await PatchProjectUserFavoriteAsync(id,
                        new ProjectUserFavoritePatchDto { IsStarred = patchPayload.IsStarred });

                return patchResult;
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while patching project with id: {id}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching project with id: {id}.");
            }
        }

        public async Task<Response<bool>> DeleteProjectAsync(Guid id)
        {
            try
            {
                await _deleteCommand.ExecuteAsync(new ProjectDeleteCommandModel() { ProjectId = id });
                var entityResult = _deleteCommand.GetResult();

                foreach (var attachment in entityResult.Attachments)
                    await _attachmentService.DeleteAttachmentAsync(attachment.Id);

                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);
                return Response<bool>.Success(true);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<bool>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while deleting project with id: {id}.");
                return Response<bool>.BadRequestError(
                    $"Error while deleting project with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CloneProjectAsync(Guid id, ProjectCloneDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<ProjectCloneCommandModel>(payload);
                commandModel.ProjectId = id;
                await _cloneCommand.ExecuteAsync(commandModel);

                var entityResult = _cloneCommand.GetResult();

                // create the related Budgets/Task
                await _budgetService.CloneBudgetsByProjectIdAsync(id, entityResult.Id);
                await _cacheOperation.RemoveAsync(CacheConstants.ProjectList);

                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while cloning project with id: {id}.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while cloning project with id: {id}.");
            }
        }

        public async Task<Response<List<ProjectSummaryDto>>> GetProjectSummariesAsync(ProjectSummaryCriteriaDto criteria)
        {
            try
            {
                var queryFilter = Mapper.Map<ProjectSummaryQueryFilter>(criteria);
                var result = _projectSummaryQuery
                    .GetQuery(queryFilter)
                    .ToList();

                return Response<List<ProjectSummaryDto>>.Success(result, result.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving projects summary.");
                return Response<List<ProjectSummaryDto>>.BadRequestError(
                    $"Error while retrieving projects summary.");
            }
        }

        public async Task<Response<ProjectSummaryDto>> GetProjectSummaryAsync(Guid id)
        {
            try
            {
                var result = _projectSummaryQuery
                    .GetQuery(new ProjectSummaryQueryFilter
                    {
                        Id = id,
                    })
                    .FirstOrDefault();
                if (result == null)
                    return Response<ProjectSummaryDto>.UnprocessableEntityError(
                        $"Error while retrieving summary project with id: {id}. Please try again.");

                return Response<ProjectSummaryDto>.Success(result);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project summary, id:{id}.");
                return Response<ProjectSummaryDto>.BadRequestError(
                    $"Error while retrieving project summary.");
            }
        }

        #region Dashboard
        public async Task<Response<ProjectCashflowDto>> GetProjectCashflowAsync(ProjectCashflowCriteriaDto criteria)
        {
            try
            {
                var queryFilter = Mapper.Map<ProjectCashflowQueryFilter>(criteria);
                var projectCashflow = _projectCashflowQuery
                    .GetQuery(queryFilter)
                    .FirstOrDefault();
                projectCashflow ??= new ProjectCashflowDto();

                return Response<ProjectCashflowDto>.Success(projectCashflow);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project cashflow.");
                return Response<ProjectCashflowDto>.BadRequestError(
                    $"Error while retrieving project cashflow.");
            }
        }

        public async Task<Response<List<ProjectUtilisationDto>>> GetProjectUtilisationAsync(ProjectUtilisationCriteriaDto criteria)
        {
            try
            {
                var queryFilter = Mapper.Map<ProjectUtilisationQueryFilter>(criteria);
                var result = _projectUtilisationQuery.GetQuery(queryFilter).ToList();

                var projectUserBillings = new List<ProjectUtilisationDto>();
                if (!result.IsNullOrEmpty())
                {
                    foreach (var user in result)
                    {
                        var billableHours = user.TimesheetEntries
                                .Where(entry => entry.BillingType == BillingType.Billable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut));

                        var nonBillableHours = user.TimesheetEntries
                                .Where(entry => entry.BillingType == BillingType.NonBillable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut));

                        var userTotalHours = billableHours + nonBillableHours;

                        projectUserBillings.Add(new ProjectUtilisationDto
                        {
                            UserId = user.UserId,
                            UserName = user.UserName,
                            BillableHours = billableHours,
                            NonBillableHours = nonBillableHours,
                            BillableHoursPercentage = billableHours != 0 ? billableHours / userTotalHours * 100 : 0M,
                            NonBillableHoursPercentage = nonBillableHours != 0 ? nonBillableHours / userTotalHours * 100 : 0M,
                        });
                    }
                }

                return Response<List<ProjectUtilisationDto>>.Success(projectUserBillings, projectUserBillings.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project utilisation.");
                return Response<List<ProjectUtilisationDto>>.BadRequestError(
                    $"Error while retrieving project utilisation.");
            }
        }

        public async Task<Response<List<ProjectRevenueDto>>> GetProjectRevenueAsync(ProjectRevenueCriteriaDto criteria)
        {
            try
            {
                var queryFilter = Mapper.Map<ProjectRevenueQueryFilter>(criteria);
                var result = _projectRevenueQuery
                    .GetQuery(queryFilter)
                    .ToList();

                return Response<List<ProjectRevenueDto>>.Success(result, result.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project utilisation.");
                return Response<List<ProjectRevenueDto>>.BadRequestError(
                    $"Error while retrieving project utilisation.");
            }
        }
        #endregion

        #region Project Invoice
        public async Task<Response<ProjectInvoiceSummaryDto>> GetProjectInvoicesSummaryAsync(Guid id)
        {
            try
            {
                var result = projectInvoiceSummaryQuery
                    .GetQuery(new() { ProjectId = id })
                    .FirstOrDefault();

                return Response<ProjectInvoiceSummaryDto>.Success(result);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project invoices summary, id:{id}.");
                return Response<ProjectInvoiceSummaryDto>.BadRequestError(
                    $"Error while retrieving project invoices summary.");
            }
        }

        public async Task<Response<List<ProjectIncomeSummaryDto>>> GetProjectIncomeSummaryAsync(Guid id, ProjectIncomeSummaryFilterDto filter)
        {
            try
            {
                var queryFilter = Mapper.Map<ProjectIncomeSummaryQueryFilter>(filter);
                queryFilter.ProjectId = id;

                var result = projectIncomeSummaryQuery
                    .GetQuery(queryFilter)
                    .ToList();

                return Response<List<ProjectIncomeSummaryDto>>.Success(result);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while retrieving project income summary, id:{id}.");
                return Response<List<ProjectIncomeSummaryDto>>.BadRequestError(
                    $"Error while retrieving project invoices summary.");
            }
        }
        #endregion

        #region Project Clients
        /// <inheritdoc/>
        public async Task<Response<ClientDto>> GetProjectClientDetailAsync(Guid id)
        {
            try
            {
                var vendor = await clientQuery
                    .GetQuery(new ClientQueryCriteria() { Id = id, ShowAllByTenant = true })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                    return Response<ClientDto>.NotFoundError($"Client with id {id} does not exist.");

                return Response<ClientDto>.Success(vendor);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving client with id {id}.", id);
                return Response<ClientDto>.BadRequestError(
                    $"Error while retrieving client with id {id}.");
            }
        }
        #endregion

        #region Private Methods
        private async Task<Response<IdResponseDto>> PatchProjectUserFavoriteAsync(Guid id, ProjectUserFavoritePatchDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<ProjectUserFavoritesSaveCommandModel>(payload);
                commandModel.ProjectId = id;
                commandModel.UserId = UserContext.UserId;
                await projectUserFavoritesSaveCommand.ExecuteAsync(commandModel);

                var entityResult = projectUserFavoritesSaveCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while patching project user favorite.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching project user favorite.");
            }
        }
        #endregion
    }
}