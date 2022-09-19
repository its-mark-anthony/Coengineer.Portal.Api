using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceTypeListQuery :
        IDbQuery2<DeviceTypeDto, DeviceTypeCriteria>
    { }

    public class DeviceTypeListQuery :
        DbQueryBase2<DeviceTypeDto, DeviceTypeCriteria>,
        IDeviceTypeListQuery
    {
        public DeviceTypeListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceTypeDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.DeviceTypes
                .Include(type => type.DeviceTypeIos)
                .ConditionalWhere(() => _criteria.GetById && _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    type => type.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Type),
                    (_criteria.Type, type => type.Type))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Description, type => type.Description))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceTypeDto(entity));
        }
    }

    public class DeviceTypeCriteria : BaseFilterCriteria
    {
        public bool GetById { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }
    }
}
