using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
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
            var taskIdList = await _context.Tasks
                .WherePropertyExists(_projectIds,
                    (source => source.ProjectId, targetId => targetId))
                .Select(entity => entity.Id)
                .ToListAsync();

            var query = new List<EntitySummaryResponseDto>()
            {
                new EntitySummaryResponseDto() { Ids = taskIdList }
            }.AsQueryable();
            return query;
        }
    }
}
