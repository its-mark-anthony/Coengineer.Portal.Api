using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public static class CableMapping
    {
        public static CableDto MapToCableDto(Cable entity)
        {
            return new CableDto
            {
                Id = entity.Id,
                ProjectId = entity.ProjectId,
                CableId = entity.CableId,
                CableNo = entity.CableNo,
                AssetType = entity.AssetType,
                AssetTypeDescription = entity.AssetTypeDescription,
                Project = entity.Project,
                ProcessArea = entity.ProcessArea,
                System = entity.System,
                Subsystem = entity.Subsystem,
                Location = entity.Location,
                Area = entity.Area,
                Facility = entity.Facility,
                Comments = entity.Comments,
                PackageNo = entity.PackageNo,
                PackageName = entity.PackageName,
                From = entity.From,
                To = entity.To,
                PlannedLength = entity.PlannedLength,
                LengthEu = entity.LengthEu,
                CableCode = entity.CableCode,
                CableClass = entity.CableClass,
                PowerSource = entity.PowerSource,
                Routing = entity.Routing,
                CableDescription = entity.CableDescription,
                DrumNumber = entity.DrumNumber,
                CableOriginDeviceDescription = entity.CableOriginDeviceDescription,
                CableType = entity.CableType,
                OriginArea = entity.OriginArea,
                OriginLocation = entity.OriginLocation,
                OriginLocationDescription = entity.OriginLocationDescription,
                LocationDescription = entity.LocationDescription,
                OriginLocationTwo = entity.OriginLocationTwo,
                AreaTwo = entity.AreaTwo,
                OriginAssetType = entity.OriginAssetType,
                CableVoltage = entity.CableVoltage,
                ElectricalSubstation = entity.ElectricalSubstation,
                OriginControlLine = entity.OriginControlLine,
                OriginChainage = entity.OriginChainage,
                SpecificConnectPointFrom = entity.SpecificConnectPointFrom,
                DestinationArea = entity.DestinationArea,
                DestinationLocation = entity.DestinationLocation,
                DestinationLocationDescription = entity.DestinationLocationDescription,
                SpecificConnectPointTo = entity.SpecificConnectPointTo,
                HelperColumnIfNeeded = entity.HelperColumnIfNeeded,
                CableLadderIdRouting = entity.CableLadderIdRouting,
                CableProcurementPackage = entity.CableProcurementPackage,
                CableInstallationScope = entity.CableInstallationScope,
                CableOriginTerminationScope = entity.CableOriginTerminationScope,
                CableDestinationTerminationScope = entity.CableDestinationTerminationScope,
                CableTestingScope = entity.CableTestingScope,
                TerminationClassification = entity.TerminationClassification,
            };
        }
    }
}