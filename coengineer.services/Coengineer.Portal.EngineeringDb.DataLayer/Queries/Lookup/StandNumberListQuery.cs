using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IStandNumberListQuery :
        IDbQuery2<StandNumberDto, StandNumberCriteria>
    { }

    public class StandNumberListQuery :
        DbQueryBase2<StandNumberDto, StandNumberCriteria>,
        IStandNumberListQuery
    {
        public StandNumberListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<StandNumberDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.StandNumbers
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    stand => stand.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Stand),
                    (_criteria.Stand, stand => stand.Stand))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToStandNumberDto(entity));
        }
    }

    public class StandNumberCriteria : BaseFilterCriteria
    {
        public string Stand { get; set; }
    }
}
