using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateSeeds : IDbSeed<ModuleTemplate>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ModuleTemplate>().HasData(RecordSet);
        }

        public static IEnumerable<ModuleTemplate> RecordSet => CacheRecordSet;

        private static readonly ModuleTemplate[] CacheRecordSet = new ModuleTemplate[]
        {
            new ModuleTemplate()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Name = EntityType.Timesheet.ToString(),
                Description = "This template is used to output timesheet reports",
                ModuleId = GetModuleByModuleCode(ModuleCode.Timesheet).Id
            },
            new ModuleTemplate()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Name = EntityType.Timeoff.ToString(),
                Description = "This template is used to output timeoff reports",
                ModuleId = GetModuleByModuleCode(ModuleCode.Timeoff).Id
            }
        };

        private static Module GetModuleByModuleCode(ModuleCode moduleCode)
        {
            return ModuleSeeds.RecordSet
                .Where(item => item.Code == moduleCode)
                .FirstOrDefault();
        }
    }
}
