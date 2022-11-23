using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public static class ProjectMapping
    {
        public static EngineeringDbProjectDto MapToProjectDto(Project entity)
        {
            return new EngineeringDbProjectDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Devices = entity.Devices?
                    .Select(device => AssetMapping.MapToDeviceDto(device))
                    .ToArray(),
                Cables = entity.Cables?
                    .Select(cable => CableMapping.MapToCableDto(cable))
                    .ToArray(),
                IsDeleted = entity.IsDeleted,
            };
        }
    }
}