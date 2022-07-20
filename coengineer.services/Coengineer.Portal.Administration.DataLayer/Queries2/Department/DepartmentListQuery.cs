using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IDepartmentListQuery :
        IDbQuery2<DepartmentDto, DepartmentListCriteria>
    { }

    public class DepartmentListQuery :
        DbQueryBase2<DepartmentDto, DepartmentListCriteria>,
        IDepartmentListQuery
    {

        public DepartmentListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DepartmentDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Departments
                .AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    department => department.Id == _criteria.Id.Value);

            return query
                .Select(entity => new DepartmentDto
                {
                    Id = entity.Id,
                    Name = entity.Name
                });
        }
    }

    public class DepartmentListCriteria : BaseFilterCriteria
    {
    }
}
