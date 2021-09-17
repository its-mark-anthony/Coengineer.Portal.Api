using System.Collections.Generic;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public class ReportOptionModel
    {
        private readonly List<OptionItemDto> _optionItems;

        public ReportOptionModel()
        {
            _optionItems = new List<OptionItemDto>();
        }

        public void AddOption(string text, dynamic value)
        {
            var optionItem = new OptionItemDto()
            {
                Text = text,
                Value = value
            };
            _optionItems.Add(optionItem);
        }

        public List<OptionItemDto> GetOptions()
        {
            return _optionItems;
        }
    }
}
