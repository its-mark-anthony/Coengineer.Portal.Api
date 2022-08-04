using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceModelListQuery :
        IDbQuery2<DeviceModelDto, DeviceModelCriteria>
    { }

    public class DeviceModelListQuery :
        DbQueryBase2<DeviceModelDto, DeviceModelCriteria>,
        IDeviceModelListQuery
    {
        public DeviceModelListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceModelDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.DeviceModels
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    model => model.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.Model),
                    (_criteria.Model, model => model.Model))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Description, model => model.Description))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceModelDto(entity));
        }
    }

    public class DeviceModelCriteria : BaseFilterCriteria
    {
        public string Model { get; set; }

        public string Description { get; set; }
    }
}
