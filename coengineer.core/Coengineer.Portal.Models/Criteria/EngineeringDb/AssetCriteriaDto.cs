using System;

namespace Coengineer.Portal.Models
{
    public class AssetCriteriaDto : BaseFilterCriteria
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

        public string SoftwareModuleName { get; set; }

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