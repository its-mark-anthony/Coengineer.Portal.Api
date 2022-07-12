using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IAssetListQuery :
        IDbQuery2<DeviceDto, AssetCriteria>
    { }

    public class AssetListQuery :
        DbQueryBase2<DeviceDto, AssetCriteria>,
        IAssetListQuery
    {
        public AssetListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceDto> BuildQuery()
        {
            var context = DbContext as EngineeringDbContext;
            var query = context.Devices
                .Include(device => device.DeviceReferenceDocuments)
                    .ThenInclude(document => document.ReferenceDocument)
                        .ThenInclude(type => type.ReferenceDocumentType)
                .Include(device => device.Type)
                .Include(device => device.Model)
                .Include(device => device.Manufacturer)
                .Include(device => device.SkidNumber)
                .Include(device => device.StandNumber)
                .Include(device => device.JunctionBoxNumber)
                .Include(device => device.NatureOfSignal)
                .Include(device => device.FailState)
                .Include(device => device.Zone)
                .Include(device => device.Bank)
                .Include(device => device.Train)
                .Include(device => device.SystemCode)
                .Include(device => device.SubsystemCode)
                .Include(device => device.DeviceAttribute)
                .ConditionalWhere(() => _criteria.GetById && _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhereContains(() => !_criteria.GetById &&
                    !string.IsNullOrWhiteSpace(_criteria.AssetName),
                    (_criteria.AssetName, device => device.AssetName))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceDto(entity));
        }
    }

    public class AssetCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}
