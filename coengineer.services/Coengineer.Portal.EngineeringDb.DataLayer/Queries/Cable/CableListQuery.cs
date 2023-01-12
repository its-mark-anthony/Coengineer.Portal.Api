using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ICableListQuery :
        IDbQuery2<CableDto, CableCriteria>
    { }

    public class CableListQuery :
        DbQueryBase2<CableDto, CableCriteria>,
        ICableListQuery
    {
        private EngineeringDbContext _context;
        public CableListQuery(
            EngineeringDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<CableDto> BuildQuery()
        {
            // once dynamic querying was fixed
            _context = DbContext as EngineeringDbContext;
            var query = _context.Cables
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    cable => cable.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    device => device.ProjectId.Equals(_criteria.ProjectId.Value))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableId),
                        _criteria.CableId, cable => cable.CableId),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetType),
                        _criteria.AssetType, cable => cable.AssetType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AssetTypeDescription),
                        _criteria.AssetTypeDescription, cable => cable.AssetTypeDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Project),
                        _criteria.Project, cable => cable.Project),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ProcessArea),
                        _criteria.ProcessArea, cable => cable.ProcessArea),
                    (() => !string.IsNullOrWhiteSpace(_criteria.System),
                        _criteria.System, cable => cable.System),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Subsystem),
                        _criteria.Subsystem, cable => cable.Subsystem),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Location),
                        _criteria.Location, cable => cable.Location),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Area),
                        _criteria.Area, cable => cable.Area),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Facility),
                        _criteria.Facility, cable => cable.Facility),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Comments),
                        _criteria.Comments, cable => cable.Comments),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PackageNo),
                        _criteria.PackageNo, cable => cable.PackageNo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PackageName),
                        _criteria.PackageName, cable => cable.PackageName),
                    (() => !string.IsNullOrWhiteSpace(_criteria.From),
                        _criteria.From, cable => cable.From),
                    (() => !string.IsNullOrWhiteSpace(_criteria.To),
                        _criteria.To, cable => cable.To),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LengthEu),
                        _criteria.LengthEu, cable => cable.LengthEu),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableClass),
                        _criteria.CableClass, cable => cable.CableClass),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PowerSource),
                        _criteria.PowerSource, cable => cable.PowerSource),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Routing),
                        _criteria.Routing, cable => cable.Routing),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableDescription),
                        _criteria.CableDescription, cable => cable.CableDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DrumNumber),
                        _criteria.DrumNumber, cable => cable.DrumNumber),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableOriginDeviceDescription),
                        _criteria.CableOriginDeviceDescription, cable => cable.CableOriginDeviceDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableType),
                        _criteria.CableType, cable => cable.CableType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginArea),
                        _criteria.OriginArea, cable => cable.OriginArea),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginLocationDescription),
                        _criteria.OriginLocationDescription, cable => cable.OriginLocationDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.LocationDescription),
                        _criteria.LocationDescription, cable => cable.LocationDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginLocationTwo),
                        _criteria.OriginLocationTwo, cable => cable.OriginLocationTwo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.AreaTwo),
                        _criteria.AreaTwo, cable => cable.AreaTwo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginAssetType),
                        _criteria.OriginAssetType, cable => cable.OriginAssetType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableVoltage),
                        _criteria.CableVoltage, cable => cable.CableVoltage),
                    (() => !string.IsNullOrWhiteSpace(_criteria.ElectricalSubstation),
                        _criteria.ElectricalSubstation, cable => cable.ElectricalSubstation),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginControlLine),
                        _criteria.OriginControlLine, cable => cable.OriginControlLine),
                    (() => !string.IsNullOrWhiteSpace(_criteria.OriginChainage),
                        _criteria.OriginChainage, cable => cable.OriginChainage),
                    (() => !string.IsNullOrWhiteSpace(_criteria.SpecificConnectPointFrom),
                        _criteria.SpecificConnectPointFrom, cable => cable.SpecificConnectPointFrom),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DestinationArea),
                        _criteria.DestinationArea, cable => cable.DestinationArea),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DestinationLocationDescription),
                        _criteria.DestinationLocationDescription, cable => cable.DestinationLocationDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DestinationLocationTwo),
                        _criteria.DestinationLocationTwo, cable => cable.DestinationLocationTwo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DestinationControlLine),
                        _criteria.DestinationControlLine, cable => cable.DestinationControlLine),
                    (() => !string.IsNullOrWhiteSpace(_criteria.DestinationAssetType),
                        _criteria.DestinationAssetType, cable => cable.DestinationAssetType),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableDestinationDeviceDescription),
                        _criteria.CableDestinationDeviceDescription, cable => cable.CableDestinationDeviceDescription),
                    (() => !string.IsNullOrWhiteSpace(_criteria.SpecificConnectPointTo),
                        _criteria.SpecificConnectPointTo, cable => cable.SpecificConnectPointTo),
                    (() => !string.IsNullOrWhiteSpace(_criteria.HelperColumnIfNeeded),
                        _criteria.HelperColumnIfNeeded, cable => cable.HelperColumnIfNeeded),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableLadderIdRouting),
                        _criteria.CableLadderIdRouting, cable => cable.CableLadderIdRouting),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableProcurementPackage),
                        _criteria.CableProcurementPackage, cable => cable.CableProcurementPackage),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableInstallationScope),
                        _criteria.CableInstallationScope, cable => cable.CableInstallationScope),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableOriginTerminationScope),
                        _criteria.CableOriginTerminationScope, cable => cable.CableOriginTerminationScope),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableDestinationTerminationScope),
                        _criteria.CableDestinationTerminationScope, cable => cable.CableDestinationTerminationScope),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CableTestingScope),
                        _criteria.CableTestingScope, cable => cable.CableTestingScope),
                    (() => !string.IsNullOrWhiteSpace(_criteria.TerminationClassification),
                        _criteria.TerminationClassification, cable => cable.TerminationClassification))
                .ConditionalWhere(() => 0 < _criteria.CableNo,
                    device => device.CableNo.Equals(_criteria.CableNo))
                .ConditionalWhere(() => 0 < _criteria.PlannedLength,
                    device => device.PlannedLength.Equals(_criteria.PlannedLength))
                .ConditionalWhere(() => 0 < _criteria.CableCode,
                    device => device.CableCode.Equals(_criteria.CableCode))
                .ConditionalWhere(() => 0 < _criteria.OriginLocation,
                    device => device.OriginLocation.Equals(_criteria.OriginLocation))
                .ConditionalWhere(() => 0 < _criteria.DestinationLocation,
                    device => device.DestinationLocation.Equals(_criteria.DestinationLocation))
                .ConditionalWhere(() => 0 < _criteria.DestinationChainage,
                    device => device.DestinationChainage.Equals(_criteria.DestinationChainage))
                .AsNoTracking();

            return query.Select(entity => CableMapping.MapToCableDto(entity));
        }
    }

    public class CableCriteria : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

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

        public double PlannedLength { get; set; }

        public string LengthEu { get; set; }

        public int CableCode { get; set; }

        public string CableClass { get; set; }

        public string PowerSource { get; set; }

        public string Routing { get; set; }

        public string CableDescription { get; set; }

        public string DrumNumber { get; set; }

        public string CableOriginDeviceDescription { get; set; }

        public string CableType { get; set; }

        public string OriginArea { get; set; }

        public int OriginLocation { get; set; }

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

        public int DestinationLocation { get; set; }

        public string DestinationLocationDescription { get; set; }

        public string DestinationLocationTwo { get; set; }

        public string DestinationControlLine { get; set; }

        public double DestinationChainage { get; set; }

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
