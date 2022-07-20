using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IPositionListQuery :
        IDbQuery2<PositionDto, PositionListCriteria>
    { }

    public class PositionListQuery :
        DbQueryBase2<PositionDto, PositionListCriteria>,
        IPositionListQuery
    {

        public PositionListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<PositionDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Positions
                .AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    position => position.Id == _criteria.Id.Value);

            return query
                .Select(entity => new PositionDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Type = entity.Type
                });
        }
    }

    public class PositionListCriteria : BaseFilterCriteria
    {
    }
}
