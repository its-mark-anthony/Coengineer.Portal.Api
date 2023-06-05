using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using Coengineer.Portal.Core.Properties;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.Domain
{
    public class ProjectResourceService : EntityServiceBase<AdministrationDbContext>, IProjectResourceService
    {
        private readonly IProjectResourceListQuery _listQuery;
        private readonly IProjectUserBillingQuery _userBillingQuery;
        private readonly IProjectTaskListQuery _projectTaskQuery;

        private readonly IProjectResourceCreateCommand _createCommand;
        private readonly IProjectResourceAssignCommand _assignCommand;
        private readonly IProjectResourceDeleteCommand _deleteCommand;

        public ProjectResourceService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<ProjectResourceService> logger,

            IProjectResourceListQuery listQuery,
            IProjectUserBillingQuery userBillingQuery,
            IProjectTaskListQuery projectTaskQuery,

            IProjectResourceCreateCommand createCommand,
            IProjectResourceAssignCommand assignCommand,
            IProjectResourceDeleteCommand deleteCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
            _userBillingQuery = userBillingQuery;
            _projectTaskQuery = projectTaskQuery;

            _createCommand = createCommand;
            _assignCommand = assignCommand;
            _deleteCommand = deleteCommand;
        }

        public async Task<Response<List<ProjectResourceSummaryDto>>> GetProjectResourcesAsync(
            Guid projectId,
            ProjectResourceCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectResourceCriteria>(criteria);
                listCriteria.ProjectId = projectId;
                var resourceSummary = await Task.Run(() => _listQuery
                    .GetQuery(listCriteria)
                    .ToList());

                if (!resourceSummary.IsNullOrEmpty())
                {
                    var tasks = await _projectTaskQuery
                        .GetQuery(new ProjectTaskListCriteria() { ProjectId = projectId })
                        .ToListAsync();

                    // Create the tree structure of the tasks obtained
                    var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTask>(
                        task => task,
                        task => !task.ParentTaskId.HasValue,
                        (parent, target) => parent.Id == target.ParentTaskId,
                        (parent, child) =>
                        {
                            parent.Tasks ??= new List<ProjectTask>();
                            parent.Tasks.Add(child);
                        },
                        (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

                    var tasksTree = new TreeStructureDirector<ProjectTask, ProjectTask>(treeBuilder)
                        .TransformTreeNodes(tasks)
                        .ToList();

                    resourceSummary.ForEach(summary =>
                    {
                        var task = tasksTree.Where(task => task.Id == summary.TaskId).FirstOrDefault();

                        summary.ProjectResources.ForEach(resource =>
                        {
                            var timesheets = task.AllTimesheetEntries
                                .Where(entry => entry.TimesheetDaily.Timesheet.UserId == resource.UserId);

                            resource.BillableHours = timesheets
                                .Where(entry => entry.BillingType == BillingType.Billable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut));
                            resource.NonBillableHours = timesheets
                                .Where(entry => entry.BillingType == BillingType.NonBillable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut));
                        });
                    });
                }


                return Response<List<ProjectResourceSummaryDto>>.Success(resourceSummary, _listQuery.GetTotalCount());
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectResourceSummaryDto>>.BadRequestError(
                    $"Error while retrieving project resources.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignProjectResourceAsync(
            Guid projectId,
            ProjectResourceAssignDto payload)
        {
            try
            {
                var validationErrors = ValidateProperties(payload);
                if (!validationErrors.IsNullOrEmpty())
                {
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));
                }

                await _createCommand.ExecuteAsync(new ProjectResourceCreateCommandModel
                {
                    ProjectId = projectId,
                    TaskId = payload.TaskId,
                    UserIds = payload.UserIds
                });

                var entityResult = _createCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while assigning project resource with user id: " +
                    $"{string.Join(",", payload.UserIds.ToArray())}.");
            }
        }

        public async Task<Response<bool>> RemoveProjectResourceAsync(
            Guid id,
            Guid projectId)
        {
            try
            {
                await _deleteCommand.ExecuteAsync(new ProjectResourceDeleteCommandModel
                {
                    ProjectResourceId = id,
                    ProjectId = projectId
                });
                var entityResult = _deleteCommand.GetResult();

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while removing assignment of id {id} on project with id: {projectId}.");
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserOnProjectResourceByTaskIdsAsync(
            Guid userId,
            IEnumerable<Guid> taskIds)
        {
            try
            {
                await _assignCommand.ExecuteAsync(new ProjectResourceAssignCommandModel
                {
                    UserId = userId,
                    TaskIds = taskIds
                });

                var entityResult = _assignCommand.GetResult();
                return Response<IdResponseDto>.Success(entityResult);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while assigning project resource with user id: " +
                    $"{string.Join(",", userId)}.");
            }
        }

        public async Task<Response<List<ProjectUserBillingDto>>> SearchProjectUserBillingsAsync(
            Guid id,
            ProjectUserBillingCriteriaDto criteria)
        {
            try
            {
                var queryCriteria = Mapper.Map<ProjectUserBillingCriteria>(criteria);
                queryCriteria.ProjectId = id;

                var result = await _userBillingQuery.GetQuery(queryCriteria).ToListAsync();

                var projectUserBillings = new List<ProjectUserBillingDto>();
                if (!result.IsNullOrEmpty())
                {
                    foreach (var user in result)
                    {
                        projectUserBillings.Add(new ProjectUserBillingDto
                        {
                            UserId = user.UserId,
                            UserName = user.UserName,
                            BillableHours = user.TimesheetEntries
                                .Where(entry => entry.BillingType == BillingType.Billable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut)),
                            NonBillableHours = user.TimesheetEntries
                                .Where(entry => entry.BillingType == BillingType.NonBillable)
                                .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))
                        });
                    }
                }

                return Response<List<ProjectUserBillingDto>>.Success(projectUserBillings, projectUserBillings.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectUserBillingDto>>.BadRequestError(
                    $"Error while retrieving user billings.");
            }
        }

        public async Task<Response<ProjectUserBillingDto>> GetProjectUserBillingAsync(
            Guid id,
            Guid userId)
        {
            try
            {
                var result = await _userBillingQuery.GetQuery(new ProjectUserBillingCriteria
                {
                    ProjectId = id,
                    UserId = userId
                }).FirstOrDefaultAsync();
                if (result == null)
                    return Response<ProjectUserBillingDto>.UnprocessableEntityError($"Could not retreive the record.");

                var projectUserBilling = new ProjectUserBillingDto
                {
                    UserId = result.UserId,
                    UserName = result.UserName,
                    BillableHours = result.TimesheetEntries
                            .Where(entry => entry.BillingType == BillingType.Billable)
                            .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut)),
                    NonBillableHours = result.TimesheetEntries
                            .Where(entry => entry.BillingType == BillingType.NonBillable)
                            .Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut))
                };

                return Response<ProjectUserBillingDto>.Success(projectUserBilling);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<ProjectUserBillingDto>.BadRequestError(
                    $"Error while retrieving user billing for User Id: {userId}.");
            }
        }
    }
}