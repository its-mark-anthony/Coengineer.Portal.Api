using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IDeviceTypeIoListQuery :
        IDbQuery2<DeviceTypeIoDto, DeviceTypeIoCriteria>
    { }

    public class DeviceTypeIoListQuery :
        DbQueryBase2<DeviceTypeIoDto, DeviceTypeIoCriteria>,
        IDeviceTypeIoListQuery
    {
        public DeviceTypeIoListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceTypeIoDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.DeviceTypeIos
                .Include(deviceTypeIo => deviceTypeIo.DeviceType)
                .ConditionalWhere(() => _criteria.DeviceTypeId.HasValue,
                    deviceTypeIo => deviceTypeIo.DeviceTypeId.Equals(_criteria.DeviceTypeId.Value))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.IoClassification),
                    (_criteria.IoClassification, deviceTypeIo => deviceTypeIo.IoClassification))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.IoType),
                    (_criteria.IoType, deviceTypeIo => deviceTypeIo.IoType))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.IoDescription),
                    (_criteria.IoDescription, deviceTypeIo => deviceTypeIo.IoDescription))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceTypeIoDto(entity));
        }
    }

    public class DeviceTypeIoCriteria : BaseFilterCriteria
    {
        public Guid? DeviceTypeId { get; set; }

        public string IoClassification { get; set; }

        public string IoType { get; set; }

        public string IoDescription { get; set; }
    }
}
