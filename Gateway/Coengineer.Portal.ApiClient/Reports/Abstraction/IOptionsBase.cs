using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IOptionsBase
    {
        Task<IEnumerable<OptionItemDto>> GetFilterOptionAsync(string fieldName, Type reportType);
    }
}
