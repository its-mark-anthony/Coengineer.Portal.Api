using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ReportOptionBase<TRequest>
    {
        protected TRequest RequestInstance { get; private set; }

        public ReportOptionBase()
        {
            RequestInstance = Activator.CreateInstance<TRequest>();
        }

        protected abstract Dictionary<string, Func<Task<List<OptionItemDto>>>> GetOptionDictionary();

        protected async Task UpdateFilterGroupOptionsAsync(ICollection<ReportFilterGroupDto> filterGroupOptions)
        {
            var optionsMap = GetOptionDictionary();
            var filters = GetFiltersFromGroup(filterGroupOptions);

            foreach (var filter in filters)
            {
                var hasObtained = optionsMap.TryGetValue(filter.FieldName, out var optionItemsFuncAsync);
                if (!hasObtained) { return; }
                filter.Options = await optionItemsFuncAsync();
            }
        }

        private List<ReportFilterDto> GetFiltersFromGroup(ICollection<ReportFilterGroupDto> filterGroups)
        {
            return filterGroups?.SelectMany(filterGroup => filterGroup.ReportFilters).ToList();
        }
    }
}
