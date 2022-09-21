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
        private EngineeringDbContext _context;
        public AssetListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<DeviceDto> BuildQuery()
        {
            // TODO (NJ.Nogot) : Add object type in ConditionalWhereContains
            // once dynamic querying was fixed
            _context = DbContext as EngineeringDbContext;
            var query = _context.Devices
                .Include(device => device.DeviceReferenceDocuments)
                    .ThenInclude(document => document.ReferenceDocument)
                .Include(device => device.DeviceReferenceDocuments)
                    .ThenInclude(document => document.ReferenceDocumentType)
                .Include(device => device.Tag)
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
                .ConditionalWhere(() => _criteria.GetById && _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.CalibratedRangeMin),
                        _criteria.CalibratedRangeMin, device => device.CalibratedRangeMin),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CalibratedRangeMax),
                        _criteria.CalibratedRangeMax, device => device.CalibratedRangeMax),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CrUnits),
                        _criteria.CrUnits, device => device.CrUnits),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ProcessRangeMax),
                        _criteria.ProcessRangeMax, device => device.ProcessRangeMax),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ProcessRangeMin),
                        _criteria.ProcessRangeMin, device => device.ProcessRangeMin),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PrUnits),
                        _criteria.PrUnits, device => device.PrUnits),
                    (() => !string.IsNullOrWhiteSpace(_criteria.RevisionChanges),
                        _criteria.RevisionChanges, device => device.RevisionChanges),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ConnectionParent),
                        _criteria.ConnectionParent, device => device.ConnectionParent),
                    (() => !string.IsNullOrWhiteSpace(_criteria.InstrumentParent),
                        _criteria.InstrumentParent, device => device.InstrumentParent),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Package),
                        _criteria.Package, device => device.Package),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PackageName),
                        _criteria.PackageName, device => device.PackageName),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DesignOwner),
                        _criteria.DesignOwner, device => device.DesignOwner),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetSubtype),
                        _criteria.AssetSubtype, device => device.AssetSubtype),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetDiscipline),
                        _criteria.AssetDiscipline, device => device.AssetDiscipline),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetLocation),
                        _criteria.AssetLocation, device => device.AssetLocation),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LocationDescription),
                        _criteria.LocationDescription, device => device.LocationDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LocationTwo),
                        _criteria.LocationTwo, device => device.LocationTwo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Direction),
                        _criteria.Direction, device => device.Direction),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ControlCabinet),
                        _criteria.ControlCabinet, device => device.ControlCabinet),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Elevation),
                        _criteria.Elevation, device => device.Elevation),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OffsetDetail),
                        _criteria.OffsetDetail, device => device.OffsetDetail),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerSource),
                        _criteria.PowerSource, device => device.PowerSource),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerSourceLocation),
                        _criteria.PowerSourceLocation, device => device.PowerSourceLocation),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerSourceTwo),
                        _criteria.PowerSourceTwo, device => device.PowerSourceTwo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerSourceTwoLocation),
                        _criteria.PowerSourceTwoLocation, device => device.PowerSourceTwoLocation),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerFactor),
                        _criteria.PowerFactor, device => device.PowerFactor),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LoadEfficiency),
                        _criteria.LoadEfficiency, device => device.LoadEfficiency),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DeratingFactor),
                        _criteria.DeratingFactor, device => device.DeratingFactor),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Dimension),
                        _criteria.Dimension, device => device.Dimension),
                    (() => !string.IsNullOrWhiteSpace(_criteria.SequenceNumber),
                        _criteria.SequenceNumber, device => device.SequenceNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ServiceDescription),
                        _criteria.ServiceDescription, device => device.ServiceDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LineVesselNumber),
                        _criteria.LineVesselNumber, device => device.LineVesselNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Plant),
                        _criteria.Plant, device => device.Plant),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Area),
                        _criteria.Area, device => device.Area),
                    (() => !string.IsNullOrWhiteSpace(_criteria.RlPositionChainage),
                        _criteria.RlPositionChainage, device => device.RlPositionChainage),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Service),
                        _criteria.Service, device => device.Service),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Variable),
                        _criteria.Variable, device => device.Variable),
                    (() => !string.IsNullOrWhiteSpace(_criteria.FieldPanelNumber),
                        _criteria.FieldPanelNumber, device => device.FieldPanelNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DpDpCoupler),
                        _criteria.DpDpCoupler, device => device.DpDpCoupler),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DpDaCoupler),
                        _criteria.DpDaCoupler, device => device.DpDaCoupler),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AfdHubNumber),
                        _criteria.AfdHubNumber, device => device.AfdHubNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DpNodeAddress),
                        _criteria.DpNodeAddress, device => device.DpNodeAddress),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PaNodeAddress),
                        _criteria.PaNodeAddress, device => device.PaNodeAddress),
                    (() => !string.IsNullOrWhiteSpace(_criteria.GsdType),
                        _criteria.GsdType, device => device.GsdType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PlcNumber),
                        _criteria.PlcNumber, device => device.PlcNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ControlPanelNumber),
                        _criteria.ControlPanelNumber, device => device.ControlPanelNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.RioRackNumber),
                        _criteria.RioRackNumber, device => device.RioRackNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PlcSlotNumber),
                        _criteria.PlcSlotNumber, device => device.PlcSlotNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ChannelNumber),
                        _criteria.ChannelNumber, device => device.ChannelNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.TerminalNumber),
                        _criteria.TerminalNumber, device => device.TerminalNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.SoftwareModuleName),
                        _criteria.SoftwareModuleName, device => device.SoftwareModuleName))
                .ConditionalWhere(() => _criteria.LoadKw.HasValue,
                    device => device.LoadKw.Equals(_criteria.LoadKw))
                .ConditionalWhere(() => _criteria.Voltage.HasValue,
                    device => device.Voltage.Equals(_criteria.Voltage))
                .ConditionalWhere(() => _criteria.Revision.HasValue,
                    device => device.Revision.Equals(_criteria.Revision))
                .ConditionalWhere(() => _criteria.FullLoadAmps.HasValue,
                    device => device.FullLoadAmps.Equals(_criteria.FullLoadAmps))
                .ConditionalWhere(() => _criteria.IsInstrument.HasValue,
                    device => device.IsInstrument.Equals(_criteria.IsInstrument))
                .ConditionalWhere(() => _criteria.IsControlled.HasValue,
                    device => device.IsControlled.Equals(_criteria.IsControlled))
                .ConditionalWhere(() => _criteria.VendorSupplied.HasValue,
                    device => device.VendorSupplied.Equals(_criteria.VendorSupplied))
                .AsNoTracking();

            return query.Select(entity => AssetMapping.MapToDeviceDto(entity));
        }
    }

    public class AssetCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public bool GetById { get; set; }

        public bool? IsInstrument { get; set; }

        public bool? VendorSupplied { get; set; }

        public bool? IsControlled { get; set; }

        public double? LoadKw { get; set; }

        public double? Voltage { get; set; }

        public double? FullLoadAmps { get; set; }

        public decimal? Revision { get; set; }

        public int? HardwiredIoNumber { get; set; }

        public int? SoftIoNumber { get; set; }

        public string SoftwareModuleName { get; set; }

        public string TerminalNumber { get; set; }

        public string AssetName { get; set; }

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

        public string Type { get; set; }

        public string Manufacturer { get; set; }

        public string Model { get; set; }

        public string SkidNumber { get; set; }

        public string StandNumber { get; set; }

        public string JunctionBoxNumber { get; set; }

        public string NatureOfSignal { get; set; }

        public string FailState { get; set; }

        public string Zone { get; set; }

        public string Bank { get; set; }

        public string Train { get; set; }

        public string SystemCode { get; set; }

        public string SubsystemCode { get; set; }

        public string CalibratedRangeMin { get; set; }

        public string CalibratedRangeMax { get; set; }

        public string CrUnits { get; set; }

        public string ProcessRangeMin { get; set; }

        public string ProcessRangeMax { get; set; }

        public string PrUnits { get; set; }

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
    }
}
