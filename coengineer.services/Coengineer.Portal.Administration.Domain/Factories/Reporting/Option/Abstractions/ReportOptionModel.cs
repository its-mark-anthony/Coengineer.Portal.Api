using Coengineer.Portal.Models;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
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
