using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class DbRequest
    {
        public Paging Paging { get; set; }

        public dynamic SearchQueries { get; set; }
    }

    // TODO: For reference
    //public class SearchQuery
    //{
    //    public string Key { get; set; }
    //    public string Type { get; set; }
    //    public dynamic Queries { get; set; }
    //}
}
