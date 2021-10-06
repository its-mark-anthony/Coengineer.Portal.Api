using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class GetTaskIdsQuery : DbQueryBase<EntitySummaryResponseDto>
    {
        private readonly ProjectDbContext _context;
        private readonly List<Guid> _projectIds;

        public GetTaskIdsQuery(
            ProjectDbContext context,
            List<Guid> projectIds)
        {
            _context = context;
            _projectIds = projectIds;
        }

        protected override async Task<IQueryable<EntitySummaryResponseDto>> PerformQueryAsync()
        {
            var allTaskIds = new List<Guid>();
            var mainTaskIds = await _context.Tasks
                .WherePropertyExists(_projectIds,
                    (source => source.ProjectId, targetId => targetId))
                .Select(entity => entity.Id)
                .ToListAsync();

            // TODO(apascual): We need to search the task ids deeply because the
            // projectid of each task was not populated. This function should be removed
            // once the changes on CE20025-491 has been implemented.
            var subTaskIds = await SearchTaskIdsTree(mainTaskIds);
            allTaskIds.AddRange(mainTaskIds);
            allTaskIds.AddRange(subTaskIds);

            var query = new List<EntitySummaryResponseDto>()
            {
                new EntitySummaryResponseDto() { Ids = allTaskIds }
            }.AsQueryable();
            return query;
        }

        private async Task<IList<Guid>> SearchTaskIdsTree(List<Guid> taskIds)
        {
            var allSubTaskIds = new List<Guid>();
            var subTaskIds = await _context.Tasks
                .WherePropertyExists(taskIds,
                    (source => source.ParentTaskId, targetId => targetId))
                .Select(entity => entity.Id)
                .ToListAsync();
            allSubTaskIds.AddRange(subTaskIds);

            if (!subTaskIds.IsNullOrEmpty())
            {
                var nextSubTaskIds = await SearchTaskIdsTree(subTaskIds);
                allSubTaskIds.AddRange(nextSubTaskIds);
            }
            return allSubTaskIds;
        }
    }
}
