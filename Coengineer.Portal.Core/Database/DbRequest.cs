using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class DbRequest
    {
        public Paging Paging { get; set; }

        public string FilterQuery { get; set; }

        public DbRequest() { }

        public DbRequest(
            string query, 
            int pageIndex = ApiConstants.DefaultPageIndex, 
            int pageSize = ApiConstants.DefaultPageSize)
        {
            Paging = new Paging()
            {
                Page = pageIndex,
                PageSize = pageSize
            };
            FilterQuery = query;
        }
    }
}
