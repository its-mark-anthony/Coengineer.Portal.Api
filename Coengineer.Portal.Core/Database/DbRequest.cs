using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class DbRequest
    {
        public IPaging Paging { get; set; }

        public IDictionary<string, string> SearchQuery { get; set; }
    }
}
