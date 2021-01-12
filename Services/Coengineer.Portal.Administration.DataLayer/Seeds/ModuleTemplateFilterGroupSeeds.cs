using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateFilterGroupSeeds : IDbSeed<ModuleTemplateColumnGroup>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ModuleTemplateFilterGroup>().HasData(RecordSet);
        }

        public static IEnumerable<ModuleTemplateFilterGroup> RecordSet => CacheRecordSet;

        private static readonly ModuleTemplateFilterGroup[] CacheRecordSet = new ModuleTemplateFilterGroup[]
        {
            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 1,
                Name = "User Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 2,
                Name = "Timesheet Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 3,
                Name = "Timesheet Period",
                Type = GroupType.DateRange
            },

            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timeoff).Id,
                DisplayOrder = 1,
                Name = "User Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timeoff).Id,
                DisplayOrder = 2,
                Name = "Timeoff Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateFilterGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timeoff).Id,
                DisplayOrder = 3,
                Name = "Timeoff Period",
                Type = GroupType.DateRange
            },
        };

        private static ModuleTemplate GetModuleTemplateByModuleCode(ModuleCode code)
        {
            return ModuleTemplateSeeds.RecordSet
                .Where(item => item.ModuleId == GetModuleByModuleCode(code).Id)
                .FirstOrDefault();
        }

        private static Module GetModuleByModuleCode(ModuleCode moduleCode)
        {
            return ModuleSeeds.RecordSet
                .Where(item => item.Code == moduleCode)
                .FirstOrDefault();
        }
    }
}
