using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public abstract class ReportTemplateBase
    {
        protected List<OptionItemDto> GetNumericSummaryOption()
        {
            return new List<OptionItemDto>()
            {
                new OptionItemDto() { Text = DataOperator.None.ToString(), Value = DataOperator.None },
                new OptionItemDto() { Text = DataOperator.Sum.ToString(), Value = DataOperator.Sum }
            };
        }
    }
}
