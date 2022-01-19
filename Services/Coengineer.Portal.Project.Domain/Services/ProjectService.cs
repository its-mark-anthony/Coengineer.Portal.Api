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
using NodaTime;

namespace Coengineer.Portal.Project.Domain
{
    public class ProjectService
        : EntityServiceBase<ProjectDbContext>, IProjectService
    {
        private readonly ITaskService _taskService;
        //private readonly IBudgetService _budgetService;

        public ProjectService(
            ProjectDbContext context,
            IMapper mapper,
            ITaskService taskService)
            //IBudgetService budgetService)
            : base(context, context.UserContext, mapper)
        {
            _taskService = taskService;
            //_budgetService = budgetService;
        }

        public async Task<Response<List<ProjectDto>>> GetProjectsAsync(
            Request<ProjectsCriteria> request)
        {
            var queryRequest = new GetProjectsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();

            if (queryResult.Failed)
            {
                return Response<List<ProjectDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntities = Mapper.Map<List<ProjectDto>>(queryResult.Data);
            mappedEntities = SetAndSortChildTasks(mappedEntities);

            return Response<List<ProjectDto>>.Success(mappedEntities, queryResult.TotalCount);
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
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<ProjectDetailsDto>(queryResult.Data.FirstOrDefault());
            mappedEntity = SetAndSortChildTasks(mappedEntity);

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

            //if (createPayload.StartDate.HasValue && createPayload.EndDate.HasValue)
            //{
            //    var durationMonth = GetProjectDurationMonths(
            //        createPayload.StartDate.Value,
            //        createPayload.EndDate.Value);

            //    createPayload.DurationMonths = Mapper.Map<ICollection<DurationMonthDto>>(durationMonth);
            //}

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

            //if (updatePayload.StartDate.HasValue && updatePayload.EndDate.HasValue)
            //{
            //    var updateDurationMonthResponse = await UpdateProjectDurationMonths(id, updatePayload.StartDate.Value, updatePayload.EndDate.Value);
            //}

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

            // Remove all Task entity related to Project
            await _taskService.DeleteAllTaskByProjectId(id);

            var queryProject = getResponse.Data.FirstOrDefault();
            queryProject.Tasks = null;
            var deleteRequest = new DeleteEntitiesCommand<DataLayer.Project>(DbContext, queryProject);
            var deleteResult = await deleteRequest.ExecuteAsync();
            if (deleteResult.Failed)
            {
                return Response<ProjectDetailsDto>.DatabaseRequestError(deleteResult.ErrorMessage);
            }

            var mappedEntity = Mapper.Map<DataLayer.Project, ProjectDetailsDto>(deleteResult.Data.FirstOrDefault());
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

            var sourceProject = response.Data.FirstOrDefault();
            var clonedTask = TreeUtility.ConvertDataByLevel(sourceProject.Tasks,
                (task => task.Tasks),
                (task => task.ParentTaskId),
                 task => task.Level);

            var clonedProject = Mapper.Map(payload, sourceProject);

            // At first Create Clone Project without Task
            clonedProject.Id = Guid.Empty;
            clonedProject.Tasks = null;

            var command = new CreateEntitiesCommand<DataLayer.Project>(
                DbContext, new[] { clonedProject });
            var createResponse = await command.ExecuteAsync();
            if (createResponse.Failed || createResponse.Data.IsNullOrEmpty())
            {
                return Response<ProjectDto>.DatabaseRequestError(createResponse.Failed ?
                        createResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
            }

            // Then create the related Tasks
            if (!clonedTask.IsNullOrEmpty())
            {
                var newProject = createResponse.Data.FirstOrDefault();
                clonedTask = ResetEntityIds(clonedTask, newProject.Id);

                var taskSaveList = new ProjectTaskSaveListDto
                {
                    Tasks = Mapper.Map<List<ProjectTaskSaveDto>>(clonedTask)
                };

                var saveResponse = await _taskService.SaveTaskAsync(newProject.Id, taskSaveList);
                if (saveResponse.Failed)
                {
                    return Response<ProjectDto>.DatabaseRequestError(Resource.GetString(CoreResource.DatabaseIssue));
                }
            }

            var mappedEntity = Mapper.Map<ProjectDto>(createResponse.Data.FirstOrDefault());
            return Response<ProjectDto>.Success(mappedEntity);
        }

        private ICollection<DataLayer.Task> ResetEntityIds(ICollection<DataLayer.Task> tasks, Guid projectId)
        {
            if (tasks.IsNullOrEmpty())
                return tasks;

            foreach (var task in tasks)
            {
                task.Id = Guid.Empty;
                task.ProjectId = projectId;
                task.ParentTaskId = task.ParentTaskId.HasValue ? (Guid?)Guid.Empty : null;
                task.Tasks = ResetEntityIds(task.Tasks, projectId);
            }
            return tasks;
        }

        private static ProjectDetailsDto SetAndSortChildTasks(ProjectDetailsDto project)
        {
            project.Tasks = TreeUtility.ConvertDataByLevel(project.Tasks,
                (task => task.Tasks),
                (task => task.ParentTaskId),
                 task => task.Level);

            project.Tasks = project.Tasks?.SortTree(
                    nameof(project.Tasks),
                    SortOrder.Ascending,
                    nameof(ProjectTaskDto.Name))?.ToList();
            return project;
        }

        private static List<ProjectDto> SetAndSortChildTasks(List<ProjectDto> projects)
        {
            projects.ForEach(project =>
            {
                project.Tasks = TreeUtility.ConvertDataByLevel(project.Tasks,
                    (task => task.Tasks),
                    (task => task.ParentTaskId),
                     task => task.Level);

                project = SortChildTasks(project);
            });
            return projects;
        }

        private static ProjectDto SortChildTasks(ProjectDto project)
        {
            project.Tasks = project.Tasks?.SortTree(
                    nameof(project.Tasks),
                    SortOrder.Ascending,
                    nameof(ProjectTaskDto.Name))?.ToList();
            return project;
        }

        //private ICollection<DurationMonth> GetProjectDurationMonths(Instant startDate, Instant endDate)
        //{
        //    var projectMonthsDuration = new List<DurationMonth>();
        //    var months = NodatimeUtility.GetMonthsByDateRange(startDate, endDate);
        //    foreach (var duration in months)
        //    {
        //        projectMonthsDuration.Add(new DurationMonth()
        //        {
        //            Month = duration.ToString()
        //        });
        //    }

        //    return projectMonthsDuration;
        //}

        //private async Task<Response<List<DurationMonthDto>>> UpdateProjectDurationMonths(
        //    Guid projectId,
        //    Instant startDate,
        //    Instant endDate)
        //{
        //    var request = new Request<DurationMonthCriteria>(
        //       new DurationMonthCriteria() { ProjectId = projectId });
        //    var queryRequest = new GetProjectDurationMonthsQuery(DbContext, request);
        //    var queryResult = await queryRequest.ExecuteQueryAsync();

        //    if (queryResult.Failed)
        //    {
        //        return Response<List<DurationMonthDto>>.DatabaseRequestError(queryResult.ErrorMessage);
        //    }

        //    // Get existing project duration
        //    var existingProjectDuration = queryResult.Data?.ToList();

        //    // Get new project duration
        //    var newProjectDuration = GetProjectDurationMonths(startDate, endDate);

        //    var addedMonths = newProjectDuration.Where(curr =>
        //        existingProjectDuration?.All(newMonth => newMonth.Month != curr.Month) ?? true);
        //    if (addedMonths.Count() > 0)
        //    {
        //        // Add new months
        //        addedMonths.ToList().ForEach(month => month.ProjectId = projectId);
        //        var createRequest = new CreateEntitiesCommand<DurationMonth>(
        //            DbContext, addedMonths.ToArray());
        //        var createResponse = await createRequest.ExecuteAsync();
        //        if (createResponse.Failed)
        //        {
        //            return Response<List<DurationMonthDto>>.DatabaseRequestError(createResponse.ErrorMessage);
        //        }

        //        var createForecastResponse = await CreateBudgetForecastByMonth(projectId, createResponse.Data);
        //        if (createForecastResponse.Failed)
        //        {
        //            return Response<List<DurationMonthDto>>.BadRequestError(createForecastResponse.Errors.ToArray());
        //        }
        //    }

        //    if (!existingProjectDuration.IsNullOrEmpty())
        //    {
        //        var deletedMonths = existingProjectDuration.Where(newMonth =>
        //            !newProjectDuration.Any(curr => curr.Month == newMonth.Month));
        //        if (deletedMonths.Count() > 0)
        //        {
        //            // Delete removed months and related forecasts
        //            var deleteRequest = new DeleteEntitiesCommand<DurationMonth>(DbContext, deletedMonths.ToArray());
        //            var deleteResponse = await deleteRequest.ExecuteAsync();
        //            if (deleteResponse.Failed || deleteResponse.Data.IsNullOrEmpty())
        //            {
        //                return Response<List<DurationMonthDto>>.DatabaseRequestError(deleteResponse.Failed ?
        //                    deleteResponse.ErrorMessage : Resource.GetString(CoreResource.DatabaseIssue));
        //            }
        //        }
        //    }
        //    var mappedEntity = Mapper.Map<List<DurationMonthDto>>(queryResult.Data);
        //    return Response<List<DurationMonthDto>>.Success(mappedEntity);
        //}

        //private async Task<Response<List<BudgetEntryForecastDto>>> CreateBudgetForecastByMonth(Guid projectId,
        //    IQueryable<DurationMonth> durationMonths)
        //{
        //    var projectBudgetResponse = await _budgetService.GetProjectBudget(projectId,
        //        new Request<ProjectBudgetCriteria>());

        //    // Add forecast of new months for existing project Budget
        //    if (!projectBudgetResponse.Data.IsNullOrEmpty())
        //    {
        //        foreach (var budget in projectBudgetResponse.Data)
        //        {
        //            List<BudgetEntryForecast> newForecasts = new List<BudgetEntryForecast>();
        //            budget.BudgetEntries?.ToList()?.ForEach(entry =>
        //            {
        //                foreach (var month in durationMonths)
        //                {
        //                    newForecasts.Add(new BudgetEntryForecast()
        //                    {
        //                        Id = Guid.Empty,
        //                        BudgetEntryId = entry.Id,
        //                        Month = month.Month,
        //                        DurationMonthId = month.Id,
        //                        ForecastValue = 0M,
        //                        ActualValue = 0M,
        //                    });
        //                }
        //            });

        //            var queryRequest = new CreateEntitiesCommand<BudgetEntryForecast>(DbContext,
        //                newForecasts.ToArray());
        //            var queryResult = await queryRequest.ExecuteAsync();
        //            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
        //                return Response<List<BudgetEntryForecastDto>>.DatabaseRequestError(queryResult.ErrorMessage);
        //        }
        //    }

        //    return Response<List<BudgetEntryForecastDto>>.Success(new List<BudgetEntryForecastDto>());
        //}
    }
}