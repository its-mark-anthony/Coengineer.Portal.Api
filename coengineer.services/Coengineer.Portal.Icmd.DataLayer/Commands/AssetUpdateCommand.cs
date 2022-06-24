using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IAssetUpdateCommand :
        IDbCommand2<AssetUpdateCommandModel, Device>
    { }

    public class AssetUpdateCommand :
        DbCommandBase2<AssetUpdateCommandModel, Device>,
        IAssetUpdateCommand
    {
        private Device _device;

        public AssetUpdateCommand(IcmdDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _device.IsInstrument = _cmd.IsInstrument;
            _device.VendorSupplied = _cmd.VendorSupplied;
            _device.IsControlled = _cmd.IsControlled;
            _device.LoadKw = _cmd.LoadKw;
            _device.Voltage = _cmd.Voltage;
            _device.FullLoadAmps = _cmd.FullLoadAmps;
            _device.Revision = _cmd.Revision;
            _device.RevisionChanges = _cmd.RevisionChanges;
            _device.AssetName = _cmd.AssetName;
            _device.ConnectionParent = _cmd.ConnectionParent;
            _device.InstrumentParent = _cmd.InstrumentParent;
            _device.Package = _cmd.Package;
            _device.PackageName = _cmd.PackageName;
            _device.DesignOwner = _cmd.DesignOwner;
            _device.AssetSubtype = _cmd.AssetSubtype;
            _device.AssetDiscipline = _cmd.AssetDiscipline;
            _device.AssetLocation = _cmd.AssetLocation;
            _device.LocationDescription = _cmd.LocationDescription;
            _device.LocationTwo = _cmd.LocationTwo;
            _device.ControlCabinet = _cmd.ControlCabinet;
            _device.Direction = _cmd.Direction;
            _device.Elevation = _cmd.Elevation;
            _device.OffsetDetail = _cmd.OffsetDetail;
            _device.PowerSource = _cmd.PowerSource;
            _device.PowerSourceLocation = _cmd.PowerSourceLocation;
            _device.PowerSourceTwo = _cmd.PowerSourceTwo;
            _device.PowerSourceTwoLocation = _cmd.PowerSourceTwoLocation;
            _device.PowerFactor = _cmd.PowerFactor;
            _device.LoadEfficiency = _cmd.LoadEfficiency;
            _device.DeratingFactor = _cmd.DeratingFactor;
            _device.Dimension = _cmd.Dimension;
            _device.SequenceNumber = _cmd.SequenceNumber;
            _device.ServiceDescription = _cmd.ServiceDescription;
            _device.LineVesselNumber = _cmd.LineVesselNumber;
            _device.Plant = _cmd.Plant;
            _device.Area = _cmd.Area;
            _device.RlPositionChainage = _cmd.RlPositionChainage;
            _device.Service = _cmd.Service;
            _device.Variable = _cmd.Variable;

            _device.DeviceTypeId = _cmd.Type?.Id ?? Guid.Empty;
            _device.Type ??= AssetMapping.MapToDeviceType(_cmd.Type);

            _device.ManufacturerId = _cmd.Manufacturer?.Id ?? Guid.Empty;
            _device.Manufacturer ??= AssetMapping.MapToManufacturer(_cmd.Manufacturer);

            _device.DeviceModelId = _cmd.Model?.Id ?? Guid.Empty;
            _device.Model ??= AssetMapping.MapToDeviceModel(_cmd.Model);

            _device.SkidNumberId = _cmd.SkidNumber?.Id ?? Guid.Empty;
            _device.SkidNumber ??= AssetMapping.MapToSkidNumber(_cmd.SkidNumber);

            _device.StandNumberId = _cmd.StandNumber?.Id ?? Guid.Empty;
            _device.StandNumber ??= AssetMapping.MapToStandNumber(_cmd.StandNumber);

            _device.JunctionBoxNumberId = _cmd.JunctionBoxNumber?.Id ?? Guid.Empty;
            _device.JunctionBoxNumber ??= AssetMapping.MapToJunctionBoxNumber(_cmd.JunctionBoxNumber);

            _device.NatureOfSignalId = _cmd.NatureOfSignal?.Id ?? Guid.Empty;
            _device.NatureOfSignal ??= AssetMapping.MapToNatureOfSignal(_cmd.NatureOfSignal);

            _device.FailStateId = _cmd.FailState?.Id ?? Guid.Empty;
            _device.FailState ??= AssetMapping.MapToFailState(_cmd.FailState);

            _device.ZoneId = _cmd.Zone?.Id ?? Guid.Empty;
            _device.Zone ??= AssetMapping.MapToServiceZone(_cmd.Zone);

            _device.BankId = _cmd.Bank?.Id ?? Guid.Empty;
            _device.Bank ??= AssetMapping.MapToServiceBank(_cmd.Bank);

            _device.TrainId = _cmd.Train?.Id ?? Guid.Empty;
            _device.Train ??= AssetMapping.MapToServiceTrain(_cmd.Train);

            _device.SystemCodeId = _cmd.SystemCode?.Id ?? Guid.Empty;
            _device.SystemCode ??= AssetMapping.MapToSystemCode(_cmd.SystemCode);

            _device.SubsystemCodeId = _cmd.SubsystemCode?.Id ?? Guid.Empty;
            _device.SubsystemCode ??= AssetMapping.MapToSubsystemCode(_cmd.SubsystemCode);

            await Task.Run(() => { DbContext.Update(_device); });

            _result = _device;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as IcmdDbContext);
            _device = context.Devices
                .Where(p => p.Id == _cmd.DeviceId)
                .FirstOrDefault();

            return !Equals(_device, null) && _device.Id != Guid.Empty;
        }
    }

    public class AssetUpdateCommandModel
    {
        public Guid DeviceId { get; set; }
        public bool IsInstrument { get; set; }
        public bool VendorSupplied { get; set; }
        public bool IsControlled { get; set; }
        public double LoadKw { get; set; }
        public double Voltage { get; set; }
        public double FullLoadAmps { get; set; }
        public decimal Revision { get; set; }
        public string RevisionChanges { get; set; }
        public string AssetName { get; set; }
        public string ConnectionParent { get; set; }
        public string InstrumentParent { get; set; }
        public string Package { get; set; }
        public string PackageName { get; set; }
        public string DesignOwner { get; set; }
        public string AssetSubtype { get; set; }
        public string AssetDiscipline { get; set; }
        public string AssetLocation { get; set; }
        public string LocationDescription { get; set; }
        public string LocationTwo { get; set; }
        public string ControlCabinet { get; set; }
        public string Direction { get; set; }
        public string Elevation { get; set; }
        public string OffsetDetail { get; set; }
        public string PowerSource { get; set; }
        public string PowerSourceLocation { get; set; }
        public string PowerSourceTwo { get; set; }
        public string PowerSourceTwoLocation { get; set; }
        public string PowerFactor { get; set; }
        public string LoadEfficiency { get; set; }
        public string DeratingFactor { get; set; }
        public string Dimension { get; set; }
        public string SequenceNumber { get; set; }
        public string ServiceDescription { get; set; }
        public string LineVesselNumber { get; set; }
        public string Plant { get; set; }
        public string Area { get; set; }
        public string RlPositionChainage { get; set; }
        public string Service { get; set; }
        public string Variable { get; set; }
        public DeviceTypeDto Type { get; set; }
        public ManufacturerDto Manufacturer { get; set; }
        public DeviceModelDto Model { get; set; }
        public SkidNumberDto SkidNumber { get; set; }
        public StandNumberDto StandNumber { get; set; }
        public JunctionBoxNumberDto JunctionBoxNumber { get; set; }
        public NatureOfSignalDto NatureOfSignal { get; set; }
        public FailStateDto FailState { get; set; }
        public ServiceZoneDto Zone { get; set; }
        public ServiceBankDto Bank { get; set; }
        public ServiceTrainDto Train { get; set; }
        public SystemCodeDto SystemCode { get; set; }
        public SubsystemCodeDto SubsystemCode { get; set; }
        public DeviceAttributeDto DeviceAttribute { get; set; }
        public IEnumerable<DeviceReferenceDocumentCreateCommandModel> DeviceReferenceDocuments { get; set; }
    }
}
