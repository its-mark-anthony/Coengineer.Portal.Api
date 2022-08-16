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
                .Include(device => device.DeviceAttribute)
                .ConditionalWhere(() => _criteria.GetById && _criteria.Id.HasValue,
                    device => device.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.AssetName),
                    device => device.Tag != null && device.Tag.AssetName.Contains(_criteria.AssetName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Type),
                    device => device.Type != null && device.Type.Type.Contains(_criteria.Type))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Manufacturer),
                    device => device.Manufacturer != null &&
                    device.Manufacturer.Name.Contains(_criteria.Manufacturer))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Model),
                    device => device.Model != null && 
                    device.Model.Model.Contains(_criteria.Model))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.SkidNumber),
                    device => device.SkidNumber != null &&
                    device.SkidNumber.Skid.Contains(_criteria.SkidNumber))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.StandNumber),
                    device => device.StandNumber != null && 
                    device.StandNumber.Stand.Contains(_criteria.StandNumber))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.JunctionBoxNumber),
                    device => device.JunctionBoxNumber != null && 
                    device.JunctionBoxNumber.Junction.Contains(_criteria.JunctionBoxNumber))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.NatureOfSignal),
                    device => device.NatureOfSignal != null &&
                    device.NatureOfSignal.Signal.Contains(_criteria.NatureOfSignal))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.FailState),
                    device => device.FailState != null && 
                    device.FailState.State.Contains(_criteria.FailState))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Zone),
                    device => device.Zone != null && device.Zone.Zone.Contains(_criteria.Zone))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Bank),
                    device => device.Bank != null && device.Bank.Bank.Contains(_criteria.Bank))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Train),
                    device => device.Train != null && device.Train.Train.Contains(_criteria.Train))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.SystemCode),
                    device => device.SystemCode != null && device.SystemCode.Code.Contains(_criteria.SystemCode))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.SubsystemCode),
                    device => device.SubsystemCode != null &&
                    device.SubsystemCode.Code.Contains(_criteria.SubsystemCode))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.CalibratedRangeMin),
                    device => device.DeviceAttribute != null && 
                    device.DeviceAttribute.CalibratedRangeMin.Contains(_criteria.CalibratedRangeMin))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.CalibratedRangeMax),
                    device => device.DeviceAttribute != null && 
                    device.DeviceAttribute.CalibratedRangeMax.Contains(_criteria.CalibratedRangeMax))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.CrUnits),
                    device => device.DeviceAttribute != null && 
                    device.DeviceAttribute.CrUnits.Contains(_criteria.CrUnits))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.ProcessRangeMin),
                    device => device.DeviceAttribute != null && 
                    device.DeviceAttribute.ProcessRangeMin.Contains(_criteria.ProcessRangeMin))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.ProcessRangeMax),
                    device => device.DeviceAttribute != null &&
                    device.DeviceAttribute.ProcessRangeMax.Contains(_criteria.ProcessRangeMax))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.PrUnits),
                    device => device.DeviceAttribute != null &&
                    device.DeviceAttribute.PrUnits.Contains(_criteria.PrUnits))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.RevisionChanges),
                    (_criteria.RevisionChanges, device => device.RevisionChanges))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.ConnectionParent),
                    (_criteria.ConnectionParent, device => device.ConnectionParent))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.InstrumentParent),
                    (_criteria.InstrumentParent, device => device.InstrumentParent))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Package),
                    (_criteria.Package, device => device.Package))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PackageName),
                    (_criteria.PackageName, device => device.PackageName))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.DesignOwner),
                    (_criteria.DesignOwner, device => device.DesignOwner))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.AssetSubtype),
                    (_criteria.AssetSubtype, device => device.AssetSubtype))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.AssetDiscipline),
                    (_criteria.AssetDiscipline, device => device.AssetDiscipline))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.AssetLocation),
                    (_criteria.AssetLocation, device => device.AssetLocation))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.LocationDescription),
                    (_criteria.LocationDescription, device => device.LocationDescription))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.LocationTwo),
                    (_criteria.LocationTwo, device => device.LocationTwo))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Direction),
                    (_criteria.Direction, device => device.Direction))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.ControlCabinet),
                    (_criteria.ControlCabinet, device => device.ControlCabinet))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Elevation),
                    (_criteria.Elevation, device => device.Elevation))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.OffsetDetail),
                    (_criteria.OffsetDetail, device => device.OffsetDetail))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PowerSource),
                    (_criteria.PowerSource, device => device.PowerSource))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PowerSourceLocation),
                    (_criteria.PowerSourceLocation, device => device.PowerSourceLocation))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PowerSourceTwo),
                    (_criteria.PowerSourceTwo, device => device.PowerSourceTwo))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PowerSourceTwoLocation),
                    (_criteria.PowerSourceTwoLocation, device => device.PowerSourceTwoLocation))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.PowerFactor),
                    (_criteria.PowerFactor, device => device.PowerFactor))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.LoadEfficiency),
                    (_criteria.LoadEfficiency, device => device.LoadEfficiency))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.DeratingFactor),
                    (_criteria.DeratingFactor, device => device.DeratingFactor))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Dimension),
                    (_criteria.Dimension, device => device.Dimension))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.SequenceNumber),
                    (_criteria.SequenceNumber, device => device.SequenceNumber))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.ServiceDescription),
                    (_criteria.ServiceDescription, device => device.ServiceDescription))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.LineVesselNumber),
                    (_criteria.LineVesselNumber, device => device.LineVesselNumber))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Plant),
                    (_criteria.Plant, device => device.Plant))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Area),
                    (_criteria.Area, device => device.Area))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.RlPositionChainage),
                    (_criteria.RlPositionChainage, device => device.RlPositionChainage))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Service),
                    (_criteria.Service, device => device.Service))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.Variable),
                    (_criteria.Variable, device => device.Variable))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.FieldPanelNumber),
                    (_criteria.FieldPanelNumber, device => device.FieldPanelNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.DpDpCoupler),
                    (_criteria.DpDpCoupler, device => device.DpDpCoupler))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.DpDaCoupler),
                    (_criteria.DpDaCoupler, device => device.DpDaCoupler))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.AfdHubNumber),
                    (_criteria.AfdHubNumber, device => device.AfdHubNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.DpNodeAddress),
                    (_criteria.DpNodeAddress, device => device.DpNodeAddress))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.PaNodeAddress),
                    (_criteria.PaNodeAddress, device => device.PaNodeAddress))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.GsdType),
                    (_criteria.GsdType, device => device.GsdType))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.PlcNumber),
                    (_criteria.PlcNumber, device => device.PlcNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.ControlPanelNumber),
                    (_criteria.ControlPanelNumber, device => device.ControlPanelNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.RioRackNumber),
                    (_criteria.RioRackNumber, device => device.RioRackNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.PlcSlotNumber),
                    (_criteria.PlcSlotNumber, device => device.PlcSlotNumber))
                .ConditionalWhereContains(() => 
                    !string.IsNullOrWhiteSpace(_criteria.ChannelNumber),
                    (_criteria.ChannelNumber, device => device.ChannelNumber))
                .ConditionalWhereContains(() =>
                    !string.IsNullOrWhiteSpace(_criteria.TerminalNumber),
                    (_criteria.TerminalNumber, device => device.TerminalNumber))
                .ConditionalWhere(() => _criteria.HardwiredIoNumber.HasValue,
                    device => device.HardwiredIoNumber.Equals(_criteria.HardwiredIoNumber))
                .ConditionalWhere(() => _criteria.SoftIoNumber.HasValue,
                    device => device.SoftIoNumber.Equals(_criteria.SoftIoNumber))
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
