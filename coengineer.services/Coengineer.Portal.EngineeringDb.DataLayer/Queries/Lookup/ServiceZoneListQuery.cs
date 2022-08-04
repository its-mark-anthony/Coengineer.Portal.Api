using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IServiceZoneListQuery :
        IDbQuery2<ServiceZoneDto, ServiceZoneCriteria>
    { }

    public class ServiceZoneListQuery :
        DbQueryBase2<ServiceZoneDto, ServiceZoneCriteria>,
        IServiceZoneListQuery
    {
        public ServiceZoneListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ServiceZoneDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.ServiceZones
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    zone => zone.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Zone),
                    (_criteria.Zone, zone => zone.Zone))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToServiceZoneDto(entity));
        }
    }

    public class ServiceZoneCriteria : BaseFilterCriteria
    {
        public string Zone { get; set; }
    }
}
