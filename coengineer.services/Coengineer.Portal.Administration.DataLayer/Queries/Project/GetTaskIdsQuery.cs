using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetTaskIdsQuery : DbQueryBase<EntitySummaryResponseDto>
    {
        private readonly AdministrationDbContext _context;
        private readonly List<Guid> _projectIds;

        public GetTaskIdsQuery(
            AdministrationDbContext context,
            List<Guid> projectIds)
            : base(context.UserContext)
        {
            _context = context;
            _projectIds = projectIds;
        }

        protected override async Task<IQueryable<EntitySummaryResponseDto>> PerformQueryAsync()
        {
            var allTaskIds = new List<Guid>();
            var mainTaskIds = await _context.ProjectTasks
                .WherePropertyExists(_projectIds,
                    (source => source.ProjectId, targetId => targetId))
                .Select(entity => entity.Id)
                .ToListAsync();

            var query = new List<EntitySummaryResponseDto>()
            {
                new EntitySummaryResponseDto() { Ids = mainTaskIds }
            }.AsQueryable();
            return query;
        }

        private async Task<IList<Guid>> SearchTaskIdsTree(List<Guid> taskIds)
        {
            var allSubTaskIds = new List<Guid>();
            var subTaskIds = await _context.ProjectTasks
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
