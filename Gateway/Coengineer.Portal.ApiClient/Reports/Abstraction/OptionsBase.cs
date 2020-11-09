using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public abstract class OptionsBase<TEntity> : IOptionsBase
    {
        protected IEnumerable<TEntity> RecordsCache;

        public async Task<IEnumerable<OptionItemDto>> GetFilterOptionAsync(string fieldName)
        {
            if (RecordsCache == null)
                RecordsCache = await GetEntitiesAsync();

            return await GetEntityFilterOptionsAsync(fieldName);
        }

        protected abstract Task<IEnumerable<TEntity>> GetEntitiesAsync();

        protected abstract Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(string fieldName);

        protected async Task<IEnumerable<OptionItemDto>> RetrieveFilterOptionAsync(string fieldName)
        {
            return await Task.Run(() =>
            {
                var fieldProperty = typeof(TEntity).GetProperty(fieldName.ToPascalCase());
                if (fieldProperty == null)
                    throw new MissingMemberException(Resource.GetString(CoreResource.FieldNotExistError, fieldName, typeof(TEntity).Name));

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
                    .Select(entity => new OptionItemDto()
                    {
                        Text = entity.GetType().GetProperty(fieldName.ToPascalCase()).GetValue(entity).ToString(),
                        Value = entity.GetType().GetProperty(nameof(EntityBaseDto.Id)).GetValue(entity).ToString()
                    });
            });
        }
    }
}
