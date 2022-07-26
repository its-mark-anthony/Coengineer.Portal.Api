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
    public class TaskService
        : EntityServiceBase<AdministrationDbContext>, ITaskService
    {
        private readonly IProjectTaskListQuery _listQuery;

        public TaskService(
            AdministrationDbContext context,
            ILogger<TaskService> logger,
            IMapper mapper,
            IProjectTaskListQuery listQuery)
            : base(context, context.UserContext, mapper, logger)
        {
            _listQuery = listQuery;
        }

        public async Task<Response<List<ProjectTaskDto>>> GetTasksAsync(
            ProjectTasksCriteriaDto criteria)
        {
            try
            {
                var listCriteria = Mapper.Map<ProjectTaskListCriteria>(criteria);
                var tasks = await _listQuery
                    .GetQuery(listCriteria)
                    .ToListAsync();

                // Create the tree structure of the tasks obtained
                var treeBuilder = new TreeBuilderCreator<ProjectTask, ProjectTaskDto>(
                    task => ProjectTaskMapping.MapToProjectTaskDto(task),
                    task => !task.ParentTaskId.HasValue,
                    (parent, target) => parent.Id == target.ParentTaskId,
                    (parent, child) => parent.Tasks.Add(child),
                    (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

                var tasksTree = new TreeStructureDirector<ProjectTask, ProjectTaskDto>(treeBuilder)
                    .TransformTreeNodes(tasks)
                    .ToList();

                var totalCount = _listQuery.GetTotalCount();
                return Response<List<ProjectTaskDto>>.Success(tasksTree, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ProjectTaskDto>>.BadRequestError(
                    $"Error while retrieving project tasks.");
            }
        }

        public async Task<Response<IdsResponseDto>> GetTaskIdsByProjects(
            ProjectTaskIdRequestDto request)
        {
            // Validate input parameter
            if (request.ProjectIds.IsNullOrEmpty())
                return Response<IdsResponseDto>.Success(null);

            // Get all task ids based on provided for project ids
            // TODO(apascual): Double check if all tasks has projectId related to it,
            // otherwise we could use the GetTasksQuery
            var query = new GetTaskIdsQuery(DbContext, request.ProjectIds.ToList());
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<IdsResponseDto>.DatabaseRequestError(response.ErrorMessage);

            return Response<IdsResponseDto>.Success(response.Data?.FirstOrDefault());
        }

        public async Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            ProjectTaskUpdateDto update)
        {
            var validationErrors = ValidateProperties(update);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            return await UpdateEntityAsync<
                ProjectTask,
                ProjectTaskUpdateDto,
                ProjectTasksCriteriaDto,
                ProjectTaskDto>(id, update);
        }
    }
}
