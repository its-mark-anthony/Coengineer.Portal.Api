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
    public class TaskService
        : EntityServiceBase<ProjectDbContext>, ITaskService
    {
        public TaskService(
            ProjectDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ProjectTaskDto>>> GetTasksAsync(
            Request<ProjectTasksCriteria> request)
        {
            var queryRequest = new GetTasksQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProjectTaskDto>>
                    .DatabaseRequestError(queryResult.ErrorMessage);

            // Create the tree structure of the tasks obtained
            var treeBuilder = new TreeBuilderCreator<DataLayer.Task, ProjectTaskDto>(
                task => Mapper.Map<ProjectTaskDto>(task),
                task => !task.ParentTaskId.HasValue,
                (parent, target) => parent.Id == target.ParentTaskId,
                (parent, child) => parent.Tasks.Add(child),
                (first, second) => first.DisplayOrder.CompareTo(second.DisplayOrder));

            var tasksTree = new TreeStructureDirector<DataLayer.Task, ProjectTaskDto>(treeBuilder)
                .TransformTreeNodes(queryResult.Data.ToList())
                .ToList();

            return Response<List<ProjectTaskDto>>.Success(tasksTree, queryResult.TotalCount);
        }

        public async Task<Response<EntitySummaryResponseDto>> GetTaskIdsByProjects(
            ProjectTaskIdRequestDto request)
        {
            // Validate input parameter
            if (request.ProjectIds.IsNullOrEmpty())
                return Response<EntitySummaryResponseDto>.Success(null);

            // Get all task ids based on provided for project ids
            // TODO(apascual): Double check if all tasks has projectId related to it,
            // otherwise we could use the GetTasksQuery
            var query = new GetTaskIdsQuery(DbContext, request.ProjectIds.ToList());
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
                return Response<EntitySummaryResponseDto>.DatabaseRequestError(response.ErrorMessage);

            return Response<EntitySummaryResponseDto>.Success(response.Data?.FirstOrDefault());
        }

        public async Task<Response<ProjectTaskDto>> UpdateTaskAsync(
            Guid id,
            ProjectTaskUpdateDto update)
        {
            // Validate properties
            var validationErrors = ValidateProperties(update);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProjectTaskDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

            return await UpdateEntityAsync<
                DataLayer.Task,
                ProjectTaskUpdateDto,
                ProjectTasksCriteria,
                ProjectTaskDto>(id, update);
        }
    }
}
