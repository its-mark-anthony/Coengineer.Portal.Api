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
                Type = entity.Type != null ? MapToDeviceTypeDto(entity.Type) : null,
                Manufacturer = entity.Manufacturer != null ? MapToManufacturerDto(entity.Manufacturer) : null,
                Model = entity.Model != null ? MapToDeviceModelDto(entity.Model) : null,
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
                SkidNumber = entity.SkidNumber != null ? MapToSkidNumberDto(entity.SkidNumber) : null,
                StandNumber = entity.StandNumber != null ? MapToStandNumberDto(entity.StandNumber) : null,
                RlPositionChainage = entity.RlPositionChainage,
                JunctionBoxNumber = entity.JunctionBoxNumber != null ? 
                    MapToJunctionBoxNumberDto(entity.JunctionBoxNumber) : null,
                NatureOfSignal = entity.NatureOfSignal != null ? MapToNatureOfSignalDto(entity.NatureOfSignal) : null,
                FailState = entity.FailState != null ? MapToFailStateDto(entity.FailState) : null,
                Revision = entity.Revision,
                RevisionChanges = entity.RevisionChanges,
                Zone = entity.Zone != null ? MapToServiceZoneDto(entity.Zone) : null,
                Bank = entity.Bank != null ? MapToServiceBankDto(entity.Bank) : null,
                Service = entity.Service,
                Variable = entity.Variable,
                Train = entity.Train != null ? MapToServiceTrainDto(entity.Train) : null,
                SystemCode = entity.SystemCode != null ? MapToSystemCodeDto(entity.SystemCode) : null,
                SubsystemCode = entity.SubsystemCode != null ? MapToSubsystemCodeDto(entity.SubsystemCode) : null,
                DeviceReferenceDocuments = entity.DeviceReferenceDocuments
                    .Select(item => MapToDeviceReferenceDocumentDto(item)).ToArray(),
                DeviceTypeId = entity.DeviceTypeId,
                DeviceAttributeId = entity.DeviceAttributeId,
            });
        }

        private static DeviceTypeDto MapToDeviceTypeDto(DeviceType deviceType)
        {
            return new DeviceTypeDto
            {
                Id = deviceType.Id,
                Type = deviceType.Type,
                Description = deviceType.Description
            };
        }

        private static ManufacturerDto MapToManufacturerDto(Manufacturer manufacturer)
        {
            return new ManufacturerDto
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description
            };
        }

        private static DeviceModelDto MapToDeviceModelDto(DeviceModel deviceModel)
        {
            return new DeviceModelDto
            {
                Id = deviceModel.Id,
                Model = deviceModel.Model,
                Description = deviceModel.Description
            };
        }

        private static SkidNumberDto MapToSkidNumberDto(SkidNumber skidNumber)
        {
            return new SkidNumberDto
            {
                Id = skidNumber.Id,
                Skid = skidNumber.Skid
            };
        }

        private static StandNumberDto MapToStandNumberDto(StandNumber standNumber)
        {
            return new StandNumberDto
            {
                Id = standNumber.Id,
                Stand = standNumber.Stand
            };
        }

        private static JunctionBoxNumberDto MapToJunctionBoxNumberDto(JunctionBoxNumber junctionBoxNumber)
        {
            return new JunctionBoxNumberDto
            {
                Id = junctionBoxNumber.Id,
                Junction = junctionBoxNumber.Junction
            };
        }

        private static NatureOfSignalDto MapToNatureOfSignalDto(NatureOfSignal natureOfSignal)
        {
            return new NatureOfSignalDto
            {
                Id = natureOfSignal.Id,
                Signal = natureOfSignal.Signal
            };
        }

        private static FailStateDto MapToFailStateDto(FailState failState)
        {
            return new FailStateDto
            {
                Id = failState.Id,
                State = failState.State
            };
        }

        private static ServiceZoneDto MapToServiceZoneDto(ServiceZone serviceZone)
        {
            return new ServiceZoneDto
            {
                Id = serviceZone.Id,
                Zone = serviceZone.Zone
            };
        }

        private static ServiceBankDto MapToServiceBankDto(ServiceBank serviceBank)
        {
            return new ServiceBankDto
            {
                Id = serviceBank.Id,
                Bank = serviceBank.Bank
            };
        }

        private static ServiceTrainDto MapToServiceTrainDto(ServiceTrain serviceTrain)
        {
            return new ServiceTrainDto
            {
                Id = serviceTrain.Id,
                Train = serviceTrain.Train
            };
        }

        private static SystemCodeDto MapToSystemCodeDto(SystemCode systemCode)
        {
            return new SystemCodeDto
            {
                Id = systemCode.Id,
                Code = systemCode.Code
            };
        }

        private static SubsystemCodeDto MapToSubsystemCodeDto(SubsystemCode subsystemCode)
        {
            return new SubsystemCodeDto
            {
                Id = subsystemCode.Id,
                Code = subsystemCode.Code
            };
        }

        private static DeviceReferenceDocumentDto MapToDeviceReferenceDocumentDto(DeviceReferenceDocument deviceRefDoc)
        {
            return new DeviceReferenceDocumentDto
            {
                Id = deviceRefDoc.Id,
                ReferenceDocumentId = deviceRefDoc.ReferenceDocumentId,
                DeviceId = deviceRefDoc.DeviceId,
            };
        }
    }

    public class AssetCriteria : BaseFilterCriteria
    {
        public string AssetName { get; set; }

        public bool GetById { get; set; }
    }
}
