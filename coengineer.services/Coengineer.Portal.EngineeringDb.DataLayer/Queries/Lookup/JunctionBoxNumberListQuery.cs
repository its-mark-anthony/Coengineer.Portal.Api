using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IJunctionBoxNumberListQuery :
        IDbQuery2<JunctionBoxNumberDto, JunctionBoxNumberCriteria>
    { }

    public class JunctionBoxNumberListQuery :
        DbQueryBase2<JunctionBoxNumberDto, JunctionBoxNumberCriteria>,
        IJunctionBoxNumberListQuery
    {
        public JunctionBoxNumberListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<JunctionBoxNumberDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.JunctionBoxNumbers
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    junction => junction.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Junction),
                    (_criteria.Junction, junction => junction.Junction))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToJunctionBoxNumberDto(entity));
        }
    }

    public class JunctionBoxNumberCriteria : BaseFilterCriteria
    {
        public string Junction { get; set; }
    }
}
