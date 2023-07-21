using Coengineer.Portal.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public abstract class ReportOptionBase<TRequest>
    {
        protected TRequest RequestInstance { get; private set; }

        public ReportOptionBase()
        {
            RequestInstance = Activator.CreateInstance<TRequest>();
        }

        protected abstract Dictionary<string, Func<Task<List<OptionItemDto>>>> GetOptionDictionary();

        protected async Task UpdateFilterGroupOptionsAsync(ICollection<ReportFilterDto> reportFilters)
        {
            var optionsMap = GetOptionDictionary();

            foreach (var filter in reportFilters)
            {
                var hasObtained = optionsMap.TryGetValue(filter.FieldName, out var optionItemsFuncAsync);
                if (!hasObtained) { continue; }
                filter.Options = await optionItemsFuncAsync();
            }
        }
    }
}
