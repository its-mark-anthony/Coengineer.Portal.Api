using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IAssetUpdateCommand :
        IDbCommand2<AssetUpdateCommandModel, Device>
    { }

    public class AssetUpdateCommand :
        DbCommandBase2<AssetUpdateCommandModel, Device>,
        IAssetUpdateCommand
    {
        private Device _device;

        public AssetUpdateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            AssetMapping.MapUpdateCommandModelToDevice(ref _device, _cmd);

            await Task.Run(() => { DbContext.Update(_device); });

            _result = _device;
        }

        protected override bool ValidateModel()
        {
            var context = DbContext as EngineeringDbContext;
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
        public int HardwiredIoNumber { get; set; }
        public int SoftIoNumber { get; set; }
        public string SoftwareModuleName { get; set; }
        public string TerminalNumber { get; set; }
        public string FieldPanelNumber { get; set; }
        public string DpDpCoupler { get; set; }
        public string DpDaCoupler { get; set; }
        public string AfdHubNumber { get; set; }
        public string DpNodeAddress { get; set; }
        public string PaNodeAddress { get; set; }
        public string GsdType { get; set; }
        public string PlcNumber { get; set; }
        public string ControlPanelNumber { get; set; }
        public string RioRackNumber { get; set; }
        public string PlcSlotNumber { get; set; }
        public string ChannelNumber { get; set; }
        public string RevisionChanges { get; set; }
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
        public string CalibratedRangeMin { get; set; }
        public string CalibratedRangeMax { get; set; }
        public string CrUnits { get; set; }
        public string ProcessRangeMin { get; set; }
        public string ProcessRangeMax { get; set; }
        public string PrUnits { get; set; }
        public Guid DeviceTypeId { get; set; }
        public Guid TagId { get; set; }
        public Guid? ManufacturerId { get; set; }
        public Guid? DeviceModelId { get; set; }
        public Guid? SkidNumberId { get; set; }
        public Guid? StandNumberId { get; set; }
        public Guid? JunctionBoxNumberId { get; set; }
        public Guid? NatureOfSignalId { get; set; }
        public Guid? FailStateId { get; set; }
        public Guid? ZoneId { get; set; }
        public Guid? BankId { get; set; }
        public Guid? TrainId { get; set; }
        public Guid? SystemCodeId { get; set; }
        public Guid? SubsystemCodeId { get; set; }
        public TagDto Tag { get; set; }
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
        public IEnumerable<DeviceReferenceDocumentCreateCommandModel> DeviceReferenceDocuments { get; set; }
    }
}
