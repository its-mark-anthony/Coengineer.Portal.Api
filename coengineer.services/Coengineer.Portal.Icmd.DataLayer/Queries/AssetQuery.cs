using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IAssetsQuery :
        IDbQuery2<DeviceDto, AssetCriteria>
    { }

    public class AssetQuery :
        DbQueryBase2<DeviceDto, AssetCriteria>,
        IAssetsQuery
    {
        public AssetQuery(
            IcmdDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceDto> BuildQuery()
        {
            var context = (DbContext as IcmdDbContext);
            var query = context.Devices
                .ConditionalWhere (() => _criteria.GetById && _criteria.Id.HasValue, 
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhereContains(() => !_criteria.GetById &&
                    !string.IsNullOrWhiteSpace(_criteria.AssetName),
                    (_criteria.AssetName, device => device.AssetName))
                .AsNoTracking();

            return query.Select(entity => new DeviceDto
            {
                Id = entity.Id,
                IsInstrument = entity.IsInstrument,
                AssetName = entity.AssetName,
                Type = entity.Type != null ? AssetMapping.MapToDeviceTypeDto(entity.Type) : null,
                Manufacturer = entity.Manufacturer != null ?
                    AssetMapping.MapToManufacturerDto(entity.Manufacturer) : null,
                Model = entity.Model != null ? AssetMapping.MapToDeviceModelDto(entity.Model) : null,
                ConnectionParent = entity.ConnectionParent,
                InstrumentParent = entity.InstrumentParent,
                Package = entity.Package,
                PackageName = entity.PackageName,
                DesignOwner = entity.DesignOwner,
                IsControlled = entity.IsControlled,
                AssetSubtype = entity.AssetSubtype,
                AssetDiscipline = entity.AssetDiscipline,
                AssetLocation = entity.AssetLocation,
                LocationDescription = entity.DesignOwner,
                LocationTwo = entity.LocationTwo,
                ControlCabinet = entity.ControlCabinet,
                Direction = entity.Direction,
                Elevation = entity.Elevation,
                Offset = entity.OffsetDetail,
                PowerSource = entity.PowerSource,
                PowerSourceLocation = entity.PowerSourceLocation,
                PowerSourceTwo = entity.PowerSourceTwo,
                PowerSourceTwoLocation = entity.PowerSourceTwoLocation,
                LoadKw = entity.LoadKw,
                Voltage = entity.Voltage,
                PowerFactor = entity.PowerFactor,
                LoadEfficiency = entity.LoadEfficiency,
                DeratingFactor = entity.DeratingFactor,
                FullLoadAmps = entity.FullLoadAmps,
                Dimension = entity.Dimension,
                SequenceNumber = entity.SequenceNumber,
                ServiceDescription = entity.ServiceDescription,
                LineVesselNumber = entity.LineVesselNumber,
                Plant = entity.Plant,
                Area = entity.Area,
                VendorSupplied = entity.VendorSupplied,
                SkidNumber = entity.SkidNumber != null ? AssetMapping.MapToSkidNumberDto(entity.SkidNumber) : null,
                StandNumber = entity.StandNumber != null ?
                    AssetMapping.MapToStandNumberDto(entity.StandNumber) : null,
                RlPositionChainage = entity.RlPositionChainage,
                JunctionBoxNumber = entity.JunctionBoxNumber != null ?
                    AssetMapping.MapToJunctionBoxNumberDto(entity.JunctionBoxNumber) : null,
                NatureOfSignal = entity.NatureOfSignal != null ? 
                    AssetMapping.MapToNatureOfSignalDto(entity.NatureOfSignal) : null,
                FailState = entity.FailState != null ? AssetMapping.MapToFailStateDto(entity.FailState) : null,
                Revision = entity.Revision,
                RevisionChanges = entity.RevisionChanges,
                Zone = entity.Zone != null ? AssetMapping.MapToServiceZoneDto(entity.Zone) : null,
                Bank = entity.Bank != null ? AssetMapping.MapToServiceBankDto(entity.Bank) : null,
                Service = entity.Service,
                Variable = entity.Variable,
                Train = entity.Train != null ? AssetMapping.MapToServiceTrainDto(entity.Train) : null,
                SystemCode = entity.SystemCode != null ? AssetMapping.MapToSystemCodeDto(entity.SystemCode) : null,
                SubsystemCode = entity.SubsystemCode != null ? 
                    AssetMapping.MapToSubsystemCodeDto(entity.SubsystemCode) : null,
                DeviceReferenceDocuments = entity.DeviceReferenceDocuments
                    .Select(item => AssetMapping.MapToDeviceReferenceDocumentDto(item)).ToArray(),
                DeviceTypeId = entity.DeviceTypeId,
                DeviceAttributeId = entity.DeviceAttributeId,
            });
        }
    }

    public class AssetCriteria : BaseFilterCriteria
    {
        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}
