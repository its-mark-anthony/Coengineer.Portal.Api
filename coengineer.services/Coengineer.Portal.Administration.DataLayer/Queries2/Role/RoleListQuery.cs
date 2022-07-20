using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IRoleListQuery :
        IDbQuery2<RoleDto, RoleListCriteria>
    { }

    public class RoleListQuery :
        DbQueryBase2<RoleDto, RoleListCriteria>,
        IRoleListQuery
    {

        public RoleListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<RoleDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Roles
                .AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    role => role.Id.Equals(_criteria.Id))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, role => role.Name),
                    (_criteria.Description, role => role.Description));

            return query
                .Select(entity => new RoleDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description,
                    IsSystemAdmin = entity.IsSystemAdmin,
                    UpdatedOn = entity.UpdatedOn,
                    UpdaterId = entity.UpdaterId,
                    UpdatedBy = entity.UpdatedBy
                });
        }
    }

    public class RoleListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
