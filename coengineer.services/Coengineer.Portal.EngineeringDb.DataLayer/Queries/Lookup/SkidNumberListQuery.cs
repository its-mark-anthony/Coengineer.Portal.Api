using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISkidNumberListQuery :
        IDbQuery2<SkidNumberDto, SkidNumberCriteria>
    { }

    public class SkidNumberListQuery :
        DbQueryBase2<SkidNumberDto, SkidNumberCriteria>,
        ISkidNumberListQuery
    {
        public SkidNumberListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<SkidNumberDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.SkidNumbers
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    skid => skid.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Skid),
                    (_criteria.Skid, skid => skid.Skid))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToSkidNumberDto(entity));
        }
    }

    public class SkidNumberCriteria : BaseFilterCriteria
    {
        public string Skid { get; set; }
    }
}
