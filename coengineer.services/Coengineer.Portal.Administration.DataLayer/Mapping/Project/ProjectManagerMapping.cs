using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ProjectManagerMapping
    {
        public static ProjectManagerDto MapToProjectManagerDto(ProjectManager projectManager)
        {
            return projectManager == null ? null : new ProjectManagerDto
            {
                Id = projectManager.Id,
                UserFullName = projectManager.UserFullName,
                CreatedOn = projectManager.CreatedOn,
                CreatorId = projectManager.CreatorId,
                CreatedBy = projectManager.CreatedBy,
            };
        }

        public static List<ProjectManagerDto> MapToProjectManagerDtoList(IEnumerable<ProjectManager> projectManagers)
        {
            if (projectManagers.IsNullOrEmpty()) return null;

            return projectManagers
                .Select(projectManager => MapToProjectManagerDto(projectManager))
                .ToList();
        }

        public static ProjectManagerDetailsDto MapToProjectManagerDetailsDto(ProjectManager projectManager)
        {
            return projectManager == null ? null : new ProjectManagerDetailsDto
            {
                Id = projectManager.Id,
                UserFullName = projectManager.UserFullName,
                CreatedOn = projectManager.CreatedOn,
                CreatorId = projectManager.CreatorId,
                CreatedBy = projectManager.CreatedBy,
                User = UserMapping.MapToUserDto(projectManager.User),
            };
        }
    }
}
