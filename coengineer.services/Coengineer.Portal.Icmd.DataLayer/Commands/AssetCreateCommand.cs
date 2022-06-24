using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IAssetCreateCommand :
        IDbCommand2<AssetCreateCommandModel, Device>
    { }

    public class AssetCreateCommand :
        DbCommandBase2<AssetCreateCommandModel, Device>,
        IAssetCreateCommand
    {
        private ICollection<Device> _devices;
        private Device _createEntityRef;

        public AssetCreateCommand(IcmdDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Device()
            {
                IsInstrument = _cmd.IsInstrument,
                AssetName = _cmd.AssetName,
                Type = AssetMapping.MapToDeviceType(_cmd.Type),
                Manufacturer = AssetMapping.MapToManufacturer(_cmd.Manufacturer),
                Model = AssetMapping.MapToDeviceModel(_cmd.Model),
                ConnectionParent = _cmd.ConnectionParent,
                InstrumentParent = _cmd.InstrumentParent,
                Package = _cmd.Package,
                PackageName = _cmd.PackageName,
                DesignOwner = _cmd.DesignOwner,
                IsControlled = _cmd.IsControlled,
                AssetSubtype = _cmd.AssetSubtype,
                AssetDiscipline = _cmd.AssetDiscipline,
                AssetLocation = _cmd.AssetLocation,
                LocationDescription = _cmd.DesignOwner,
                LocationTwo = _cmd.LocationTwo,
                ControlCabinet = _cmd.ControlCabinet,
                Direction = _cmd.Direction,
                Elevation = _cmd.Elevation,
                OffsetDetail = _cmd.OffsetDetail,
                PowerSource = _cmd.PowerSource,
                PowerSourceLocation = _cmd.PowerSourceLocation,
                PowerSourceTwo = _cmd.PowerSourceTwo,
                PowerSourceTwoLocation = _cmd.PowerSourceTwoLocation,
                LoadKw = _cmd.LoadKw,
                Voltage = _cmd.Voltage,
                PowerFactor = _cmd.PowerFactor,
                LoadEfficiency = _cmd.LoadEfficiency,
                DeratingFactor = _cmd.DeratingFactor,
                FullLoadAmps = _cmd.FullLoadAmps,
                Dimension = _cmd.Dimension,
                SequenceNumber = _cmd.SequenceNumber,
                ServiceDescription = _cmd.ServiceDescription,
                LineVesselNumber = _cmd.LineVesselNumber,
                Plant = _cmd.Plant,
                Area = _cmd.Area,
                VendorSupplied = _cmd.VendorSupplied,
                SkidNumber = AssetMapping.MapToSkidNumber(_cmd.SkidNumber),
                StandNumber = AssetMapping.MapToStandNumber(_cmd.StandNumber),
                RlPositionChainage = _cmd.RlPositionChainage,
                JunctionBoxNumber = AssetMapping.MapToJunctionBoxNumber(_cmd.JunctionBoxNumber),
                NatureOfSignal = AssetMapping.MapToNatureOfSignal(_cmd.NatureOfSignal),
                FailState = AssetMapping.MapToFailState(_cmd.FailState),
                Revision = _cmd.Revision,
                RevisionChanges = _cmd.RevisionChanges,
                Zone = AssetMapping.MapToServiceZone(_cmd.Zone),
                Bank = AssetMapping.MapToServiceBank(_cmd.Bank),
                Service = _cmd.Service,
                Variable = _cmd.Variable,
                Train = AssetMapping.MapToServiceTrain(_cmd.Train),
                SystemCode = AssetMapping.MapToSystemCode(_cmd.SystemCode),
                SubsystemCode = AssetMapping.MapToSubsystemCode(_cmd.SubsystemCode),
                DeviceReferenceDocuments = CreateDeviceReferenceDocumentItems()
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as IcmdDbContext);

            _devices = context.Devices
                .Where(p => p.AssetName == _cmd.AssetName)
                .ToList();

            return !_cmd.AssetName.Equals(Guid.Empty);
        }

        private ICollection<DeviceReferenceDocument> CreateDeviceReferenceDocumentItems()
        {
            if (_cmd.DeviceReferenceDocuments.IsNullOrEmpty())
                return null;

            return _cmd.DeviceReferenceDocuments
                .Select(item => new DeviceReferenceDocument()
                {
                    ReferenceDocumentId = item.ReferenceDocumentId,
                    DeviceId = item.DeviceId,
                }).ToArray();
        }
    }

    public class AssetCreateCommandModel
    {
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
