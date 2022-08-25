using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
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

        public AssetCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            var context = (DbContext as EngineeringDbContext);

            _createEntityRef = new Device()
            {
                IsInstrument = _cmd.IsInstrument,
                Tag = AssetMapping.MapToTag(_cmd.Tag),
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
                AfdHubNumber = _cmd.AfdHubNumber,
                ChannelNumber = _cmd.ChannelNumber,
                ControlPanelNumber = _cmd.ControlPanelNumber,
                DpDaCoupler = _cmd.DpDaCoupler,
                DpDpCoupler = _cmd.DpDpCoupler,
                DpNodeAddress = _cmd.DpNodeAddress,
                FieldPanelNumber = _cmd.FieldPanelNumber,
                GsdType = _cmd.GsdType,
                PaNodeAddress = _cmd.PaNodeAddress,
                PlcNumber = _cmd.PlcNumber,
                PlcSlotNumber = _cmd.PlcSlotNumber,
                RioRackNumber = _cmd.RioRackNumber,
                SoftwareModuleName = _cmd.SoftwareModuleName,
                TerminalNumber = _cmd.TerminalNumber,
                CalibratedRangeMax = _cmd.CalibratedRangeMax,
                CalibratedRangeMin = _cmd.CalibratedRangeMin,
                CrUnits = _cmd.CrUnits,
                ProcessRangeMax = _cmd.ProcessRangeMax,
                ProcessRangeMin = _cmd.ProcessRangeMin,
                PrUnits = _cmd.PrUnits,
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
                DeviceReferenceDocuments = CreateDeviceReferenceDocumentItems(),
                DeviceIos = CreateDeviceIoItems(),
                ProjectId = _cmd.ProjectId,
                TagId = _cmd.TagId,
                DeviceTypeId = _cmd.DeviceTypeId,
                DeviceModelId = _cmd.DeviceModelId,
                ManufacturerId = _cmd.ManufacturerId,
                SkidNumberId = _cmd.SkidNumberId,
                StandNumberId = _cmd.StandNumberId,
                JunctionBoxNumberId = _cmd.JunctionBoxNumberId,
                NatureOfSignalId = _cmd.NatureOfSignalId,
                FailStateId = _cmd.FailStateId,
                ZoneId = _cmd.ZoneId,
                BankId = _cmd.BankId,
                TrainId = _cmd.TrainId,
                SubsystemCodeId = _cmd.SubsystemCodeId,
                SystemCodeId = _cmd.SystemCodeId
            };

            if (!_createEntityRef.DeviceReferenceDocuments.IsNullOrEmpty())
            {
                ICollection<DeviceReferenceDocument> updatedDeviceReferenceDocuments
                    = new List<DeviceReferenceDocument>();
                foreach (var deviceRefDoc in _createEntityRef.DeviceReferenceDocuments)
                {
                    DeviceReferenceDocument updatedDeviceRefDoc = new DeviceReferenceDocument();
                    var referenceDoc = context.ReferenceDocuments
                        .SingleOrDefault(document => document.Id == deviceRefDoc.ReferenceDocumentId);

                    var documentType = context.ReferenceDocumentTypes
                        .SingleOrDefault(docType => docType.Id == deviceRefDoc.ReferenceDocumentTypeId);

                    updatedDeviceRefDoc.ReferenceDocumentId = deviceRefDoc.ReferenceDocumentId;
                    updatedDeviceRefDoc.ReferenceDocument = null;

                    updatedDeviceRefDoc.ReferenceDocumentTypeId = deviceRefDoc.ReferenceDocumentTypeId;
                    updatedDeviceRefDoc.ReferenceDocumentType = null;

                    updatedDeviceReferenceDocuments.Add(updatedDeviceRefDoc);
                }

                _createEntityRef.DeviceReferenceDocuments = updatedDeviceReferenceDocuments;
            }

            // Update existing Tag
            if (!Equals(_cmd.Tag?.Id, null) && _cmd.Tag.Id != Guid.Empty)
            {
                var deviceTag = context.Tags
                    .SingleOrDefault(tag => tag.Id == _cmd.Tag.Id);
                if (deviceTag != null)
                {
                    deviceTag = AssetMapping.MapToTag(_cmd.Tag);
                    await Task.Run(() => DbContext.UpdateRange(deviceTag));
                }
                _createEntityRef.TagId = _cmd.Tag.Id;
                _createEntityRef.Tag = null;
            }

            // Update existing Type
            if (!Equals(_cmd.Type?.Id, null) && _cmd.Type.Id != Guid.Empty)
            {
                var deviceType = context.DeviceTypes
                    .SingleOrDefault(type => type.Id == _cmd.Type.Id);
                if (deviceType != null)
                {
                    deviceType = AssetMapping.MapToDeviceType(_cmd.Type);
                    await Task.Run(() => DbContext.UpdateRange(deviceType));
                }
                _createEntityRef.DeviceTypeId = _cmd.Type.Id;
                _createEntityRef.Type = null;
            }

            // Update existing Manufacturer
            if (!Equals(_cmd.Manufacturer?.Id, null) && _cmd.Manufacturer.Id != Guid.Empty)
            {
                var manufacturer = context.Manufacturers
                    .SingleOrDefault(manufacturer => manufacturer.Id == _cmd.Manufacturer.Id);
                if (manufacturer != null)
                {
                    manufacturer = AssetMapping.MapToManufacturer(_cmd.Manufacturer);
                    await Task.Run(() => DbContext.UpdateRange(manufacturer));
                }
                _createEntityRef.ManufacturerId = _cmd.Manufacturer.Id;
                _createEntityRef.Manufacturer = null;
            }

            // Update existing Device Model
            if (!Equals(_cmd.Model?.Id, null) && _cmd.Model.Id != Guid.Empty)
            {
                var model = context.DeviceModels
                    .SingleOrDefault(model => model.Id == _cmd.Model.Id);
                if (model != null)
                {
                    model = AssetMapping.MapToDeviceModel(_cmd.Model);
                    await Task.Run(() => DbContext.UpdateRange(model));
                }
                _createEntityRef.DeviceModelId = _cmd.Model.Id;
                _createEntityRef.Model = null;
            }

            // Update existing Skid Number
            if (!Equals(_cmd.SkidNumber?.Id, null) && _cmd.SkidNumber.Id != Guid.Empty)
            {
                var skidNumber = context.SkidNumbers
                    .SingleOrDefault(skidNumber => skidNumber.Id == _cmd.SkidNumber.Id);
                if (skidNumber != null)
                {
                    skidNumber = AssetMapping.MapToSkidNumber(_cmd.SkidNumber);
                    await Task.Run(() => DbContext.UpdateRange(skidNumber));
                }
                _createEntityRef.SkidNumberId = _cmd.SkidNumber.Id;
                _createEntityRef.SkidNumber = null;
            }

            // Update existing Stand Number
            if (!Equals(_cmd.StandNumber?.Id, null) && _cmd.StandNumber.Id != Guid.Empty)
            {
                var sandNumber = context.StandNumbers
                    .SingleOrDefault(sandNumber => sandNumber.Id == _cmd.StandNumber.Id);
                if (sandNumber != null)
                {
                    sandNumber = AssetMapping.MapToStandNumber(_cmd.StandNumber);
                    await Task.Run(() => DbContext.UpdateRange(sandNumber));
                }
                _createEntityRef.StandNumberId = _cmd.StandNumber.Id;
                _createEntityRef.StandNumber = null;
            }

            // Update existing Junction Box Number
            if (!Equals(_cmd.JunctionBoxNumber?.Id, null) && _cmd.JunctionBoxNumber.Id != Guid.Empty)
            {
                var junctionBoxNumber = context.JunctionBoxNumbers
                    .SingleOrDefault(junctionBoxNumber => junctionBoxNumber.Id == _cmd.JunctionBoxNumber.Id);
                if (junctionBoxNumber != null)
                {
                    junctionBoxNumber = AssetMapping.MapToJunctionBoxNumber(_cmd.JunctionBoxNumber);
                    await Task.Run(() => DbContext.UpdateRange(junctionBoxNumber));
                }
                _createEntityRef.JunctionBoxNumberId = _cmd.JunctionBoxNumber.Id;
                _createEntityRef.JunctionBoxNumber = null;
            }

            // Update existing Nature Of Signal
            if (!Equals(_cmd.NatureOfSignal?.Id, null) && _cmd.NatureOfSignal.Id != Guid.Empty)
            {
                var natureOfSignal = context.NatureOfSignals
                    .SingleOrDefault(natureOfSignal => natureOfSignal.Id == _cmd.NatureOfSignal.Id);
                if (natureOfSignal != null)
                {
                    natureOfSignal = AssetMapping.MapToNatureOfSignal(_cmd.NatureOfSignal);
                    await Task.Run(() => DbContext.UpdateRange(natureOfSignal));
                }
                _createEntityRef.NatureOfSignalId = _cmd.NatureOfSignal.Id;
                _createEntityRef.NatureOfSignal = null;
            }

            // Update existing Fail State
            if (!Equals(_cmd.FailState?.Id, null) && _cmd.FailState.Id != Guid.Empty)
            {
                var failState = context.FailStates
                    .SingleOrDefault(failState => failState.Id == _cmd.FailState.Id);
                if (failState != null)
                {
                    failState = AssetMapping.MapToFailState(_cmd.FailState);
                    await Task.Run(() => DbContext.UpdateRange(failState));
                }
                _createEntityRef.FailStateId = _cmd.FailState.Id;
                _createEntityRef.FailState = null;
            }

            // Update existing Service Zone
            if (!Equals(_cmd.Zone?.Id, null) && _cmd.Zone.Id != Guid.Empty)
            {
                var zone = context.ServiceZones
                    .SingleOrDefault(zone => zone.Id == _cmd.Zone.Id);
                if (zone != null)
                {
                    zone = AssetMapping.MapToServiceZone(_cmd.Zone);
                    await Task.Run(() => DbContext.UpdateRange(zone));
                }
                _createEntityRef.ZoneId = _cmd.Zone.Id;
                _createEntityRef.Zone = null;
            }

            // Update existing Service Bank
            if (!Equals(_cmd.Bank?.Id, null) && _cmd.Bank.Id != Guid.Empty)
            {
                var bank = context.ServiceBanks
                    .SingleOrDefault(bank => bank.Id == _cmd.Bank.Id);
                if (bank != null)
                {
                    bank = AssetMapping.MapToServiceBank(_cmd.Bank);
                    await Task.Run(() => DbContext.UpdateRange(bank));
                }
                _createEntityRef.BankId = _cmd.Bank.Id;
                _createEntityRef.Bank = null;
            }

            // Update existing Service Train
            if (!Equals(_cmd.Train?.Id, null) && _cmd.Train.Id != Guid.Empty)
            {
                var train = context.ServiceTrains
                    .SingleOrDefault(bank => bank.Id == _cmd.Train.Id);
                if (train != null)
                {
                    train = AssetMapping.MapToServiceTrain(_cmd.Train);
                    await Task.Run(() => DbContext.UpdateRange(train));
                }
                _createEntityRef.TrainId = _cmd.Train.Id;
                _createEntityRef.Train = null;
            }

            // Update existing System Code
            if (!Equals(_cmd.SystemCode?.Id, null) && _cmd.SystemCode.Id != Guid.Empty)
            {
                var systemCode = context.SystemCodes
                    .SingleOrDefault(systemCode => systemCode.Id == _cmd.SystemCode.Id);
                if (systemCode != null)
                {
                    systemCode = AssetMapping.MapToSystemCode(_cmd.SystemCode);
                    await Task.Run(() => DbContext.UpdateRange(systemCode));
                }
                _createEntityRef.SystemCodeId = _cmd.SystemCode.Id;
                _createEntityRef.SystemCode = null;
            }

            // Update existing SubSystem Code
            if (!Equals(_cmd.SubsystemCode?.Id, null) && _cmd.SubsystemCode.Id != Guid.Empty)
            {
                var subSystemCode = context.SubsystemCodes
                    .SingleOrDefault(subSystemCode => subSystemCode.Id == _cmd.SubsystemCode.Id);

                _createEntityRef.SubsystemCodeId = _cmd.SubsystemCode.Id;
                _createEntityRef.SubsystemCode = null;
            }

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            _devices = context.Devices
                .Where(p => p.TagId == _cmd.TagId)
                .ToList();

            return !_cmd.TagId.Equals(Guid.Empty);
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
                    ReferenceDocumentTypeId = item.ReferenceDocumentTypeId,
                    ReferenceDocument = AssetMapping.MapToReferenceDocument(item.ReferenceDocument),
                    ReferenceDocumentType = AssetMapping.MapToReferenceDocumentType(item.ReferenceDocumentType)
                }).ToArray();
        }

        private ICollection<DeviceIo> CreateDeviceIoItems()
        {
            if (_cmd.DeviceIos.IsNullOrEmpty())
                return null;

            return _cmd.DeviceIos
                .Select(item => new DeviceIo()
                {
                    DeviceId = item.DeviceId,
                    IoType = item.IoType,
                    IoClassification = item.IoClassification,
                    IoDescription = item.IoDescription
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
        public Guid ProjectId { get; set; }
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
        public IEnumerable<DeviceIoCreateCommandModel> DeviceIos { get; set; }
    }
}
