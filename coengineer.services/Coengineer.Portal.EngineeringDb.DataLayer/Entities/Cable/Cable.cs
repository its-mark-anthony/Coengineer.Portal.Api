using Coengineer.Portal.Core;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class Cable : DbEntityBase
    {
        public Guid ProjectId { get; set; }

        public int CableNo { get; set; }

        public string CableId { get; set; }

        public string AssetType { get; set; }

        public string AssetTypeDescription { get; set; }

        public string Project { get; set; }

        public string ProcessArea { get; set; }

        public string System { get; set; }

        public string Subsystem { get; set; }

        public string Location { get; set; }

        public string Area { get; set; }

        public string Facility { get; set; }

        public string Comments { get; set; }

        public string PackageNo { get; set; }

        public string PackageName { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public double? PlannedLength { get; set; }

        public string LengthEu { get; set; }

        public int? CableCode { get; set; }

        public string CableClass { get; set; }

        public string PowerSource { get; set; }

        public string Routing { get; set; }

        public string CableDescription { get; set; }

        public string DrumNumber { get; set; }

        public string CableOriginDeviceDescription { get; set; }

        public string CableType { get; set; }

        public string OriginArea { get; set; }

        public int? OriginLocation { get; set; }

        public string OriginLocationDescription { get; set; }

        public string LocationDescription { get; set; }

        public string OriginLocationTwo { get; set; }

        public string AreaTwo { get; set; }

        public string OriginAssetType { get; set; }

        public string CableVoltage { get; set; }

        public string ElectricalSubstation { get; set; }

        public string OriginControlLine { get; set; }

        public string OriginChainage { get; set; }

        public string SpecificConnectPointFrom { get; set; }

        public string DestinationArea { get; set; }

        public int? DestinationLocation { get; set; }

        public string DestinationLocationDescription { get; set; }

        public string DestinationLocationTwo { get; set; }

        public string DestinationControlLine { get; set; }

        public double? DestinationChainage { get; set; }

        public string DestinationAssetType { get; set; }

        public string CableDestinationDeviceDescription { get; set; }

        public string SpecificConnectPointTo { get; set; }

        public string HelperColumnIfNeeded { get; set; }

        public string CableLadderIdRouting { get; set; }

        public string CableProcurementPackage { get; set; }

        public string CableInstallationScope { get; set; }

        public string CableOriginTerminationScope { get; set; }

        public string CableDestinationTerminationScope { get; set; }

        public string CableTestingScope { get; set; }

        public string TerminationClassification { get; set; }
    }
}
