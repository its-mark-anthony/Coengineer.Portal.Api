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
    public class GetTaskIdsQuery : DbQueryBase<IdsResponseDto>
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

        protected override async Task<IQueryable<IdsResponseDto>> PerformQueryAsync()
        {
            var allTaskIds = new List<Guid>();
            var mainTaskIds = await _context.ProjectTasks
                .WherePropertyExists(_projectIds,
                    (source => source.ProjectId, targetId => targetId))
                .Select(entity => entity.Id)
                .ToListAsync();

            var query = new List<IdsResponseDto>()
            {
                new IdsResponseDto() { Ids = mainTaskIds }
            }.AsQueryable();
            return query;
        }
    }
}
