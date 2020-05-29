using System.Text;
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
            Paging = new Paging(pageIndex, pageSize);
            FilterQuery = query;
        }

        /// <summary>
        /// Converts the db request into parameterquery with appended endpoint
        /// </summary>
        /// <param name="endpoint">Endpoint to append on the request parameter query</param>
        /// <returns>Parameter query string</returns>
        public string ToParameterQueryString(string endpoint)
        {
            return $"{endpoint}?{ToParameterQueryString()}";
        }

        /// <summary>
        /// Converts the db request into parameterquery
        /// </summary>
        /// <returns>Parameter query string</returns>
        public string ToParameterQueryString()
        {
            var queryParameter = new StringBuilder();

            // Add query
            if (!string.IsNullOrWhiteSpace(FilterQuery))
            {
                queryParameter.Append($"query={FilterQuery}&");
            }

            // Add paging
            if (!Equals(Paging, null))
            {
                queryParameter.Append($"page={ Paging.Page }&pageSize={ Paging.PageSize }");
            }
            return queryParameter.ToString();
        }
    }
}
