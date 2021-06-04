using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class OptionsBase<TEntity> : IOptionsBase
    {
        protected IEnumerable<TEntity> RecordsCache;
        private Dictionary<ModuleCode, Type> moduleReports;

        public async Task<IEnumerable<OptionItemDto>> GetFilterOptionAsync(
            string fieldName,
            Type reportType)
        {
            if (RecordsCache == null)
                RecordsCache = await GetEntitiesAsync();
            if (moduleReports == null)
                moduleReports = await GetModuleReportAsync();

            return await GetEntityFilterOptionsAsync(fieldName, reportType);
        }

        protected abstract Task<IEnumerable<TEntity>> GetEntitiesAsync();

        protected abstract Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(
            string fieldName,
            Type reportType);

        protected async Task<IEnumerable<OptionItemDto>> RetrieveFilterOptionAsync(
            string fieldName,
            Type reportType)
        {
            return await Task.Run(() =>
            {
                var fieldProperty = typeof(TEntity).GetProperty(fieldName.ToPascalCase());
                if (fieldProperty == null)
                {
                    throw new MissingMemberException(
                        Resource.GetString(CoreResource.FieldNotExistError, fieldName, typeof(TEntity).Name));
                }

                if (fieldProperty.PropertyType.IsEnum)
                {
                    return Enum.GetNames(fieldProperty.PropertyType)
                        .Where(enumName => enumName != "None")
                        .Select(enumName => new OptionItemDto()
                        {
                            Text = enumName,
                            Value = enumName
                        });
                }

                return RecordsCache
                    .Select(entity => {
                        var property = reportType
                            .GetProperty(fieldName.ToPascalCase());
                        if (property == null)
                        {
                            property = reportType
                                .GetProperty(fieldName.ToPlural().ToPascalCase());
                        }

                        var text = entity
                            .GetType()
                            .GetProperty(fieldName.ToPascalCase())
                            .GetValue(entity).ToString();
                        var value = (property != null) ?
                            text :
                            entity
                                .GetType()
                                .GetProperty(nameof(EntityBaseDto.Id))
                                .GetValue(entity).ToString();

                        return new OptionItemDto()
                        {
                            Value = value,
                            Text = text
                        };
                    });
            });
        }

        private async Task<Dictionary<ModuleCode, Type>> GetModuleReportAsync()
        {
            return await Task.Run(() => {
                var reports = new Dictionary<ModuleCode, Type>();

                reports.Add(ModuleCode.Timeoff, typeof(TimeoffReportDto));
                reports.Add(ModuleCode.Timesheet, typeof(TimesheetReportDto));

                return reports;
            });
        }
    }
}
