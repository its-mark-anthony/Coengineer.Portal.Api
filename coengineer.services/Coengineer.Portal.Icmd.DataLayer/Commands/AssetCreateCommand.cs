using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public interface IAssetCreateCommand :
        IDbCommand2<AssetCreateCommandModel, Device>
    { }

    public class AssetCreateCommand :
        DbCommandBase2<AssetCreateCommandModel, Device>,
        IAssetCreateCommand
    {
        private readonly IMapper _mapper;

        private ICollection<Device> _devices;
        private Device _createEntityRef;

        public AssetCreateCommand(IcmdDbContext dbContext,
            IMapper mapper)
            : base(dbContext, dbContext.UserContext)
        { _mapper = mapper; }


        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Device()
            {
                IsInstrument = _cmd.IsInstrument,
                AssetName = _cmd.AssetName,
                Type = _mapper.Map<DeviceType>(_cmd.Type),
                Manufacturer = _mapper.Map<Manufacturer>(_cmd.Manufacturer),
                Model = _mapper.Map<DeviceModel>(_cmd.Model),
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
                SkidNumber = _mapper.Map<SkidNumber>(_cmd.SkidNumber),
                StandNumber = _mapper.Map<StandNumber>(_cmd.StandNumber),
                RlPositionChainage = _cmd.RlPositionChainage,
                JunctionBoxNumber = _mapper.Map<JunctionBoxNumber>(_cmd.JunctionBoxNumber),
                NatureOfSignal = _mapper.Map<NatureOfSignal>(_cmd.NatureOfSignal),
                FailState = _mapper.Map<FailState>(_cmd.FailState),
                Revision = _cmd.Revision,
                RevisionChanges = _cmd.RevisionChanges,
                Zone = _mapper.Map<ServiceZone>(_cmd.Zone),
                Bank = _mapper.Map<ServiceBank>(_cmd.Bank),
                Service = _cmd.Service,
                Variable = _cmd.Variable,
                Train = _mapper.Map<ServiceTrain>(_cmd.Train),
                SystemCode = _mapper.Map<SystemCode>(_cmd.SystemCode),
                SubsystemCode = _mapper.Map<SubsystemCode>(_cmd.SubsystemCode),
                DeviceReferenceDocuments = _mapper.Map<List<DeviceReferenceDocument>>
                                            (_cmd.DeviceReferenceDocuments)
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
        public DeviceType Type { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public DeviceModel Model { get; set; }
        public SkidNumber SkidNumber { get; set; }
        public StandNumber StandNumber { get; set; }
        public JunctionBoxNumber JunctionBoxNumber { get; set; }
        public NatureOfSignal NatureOfSignal { get; set; }
        public FailState FailState { get; set; }
        public ServiceZone Zone { get; set; }
        public ServiceBank Bank { get; set; }
        public ServiceTrain Train { get; set; }
        public SystemCode SystemCode { get; set; }
        public SubsystemCode SubsystemCode { get; set; }
        public DeviceAttribute DeviceAttribute { get; set; }
        public IEnumerable<DeviceReferenceDocument> DeviceReferenceDocuments { get; set; }
    }
}
