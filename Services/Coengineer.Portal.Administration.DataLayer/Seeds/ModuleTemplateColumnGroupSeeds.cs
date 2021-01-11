using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateColumnGroupSeeds : IDbSeed<ModuleTemplateColumnGroup>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ModuleTemplateColumnGroup>().HasData(RecordSet);
        }

        public static IEnumerable<ModuleTemplateColumnGroup> RecordSet => CacheRecordSet;

        private static readonly ModuleTemplateColumnGroup[] CacheRecordSet = new ModuleTemplateColumnGroup[]
        {
            new ModuleTemplateColumnGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 1,
                Name = "User Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateColumnGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 2,
                Name = "Timesheet Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateColumnGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timesheet).Id,
                DisplayOrder = 3,
                Name = "Timesheet Period",
                Type = GroupType.DateRange
            },

            new ModuleTemplateColumnGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timeoff).Id,
                DisplayOrder = 1,
                Name = "User Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateColumnGroup
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateId = GetModuleTemplateByModuleCode(ModuleCode.Timeoff).Id,
                DisplayOrder = 2,
                Name = "Timeoff Details",
                Type = GroupType.Custom
            },
            new ModuleTemplateColumnGroup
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
