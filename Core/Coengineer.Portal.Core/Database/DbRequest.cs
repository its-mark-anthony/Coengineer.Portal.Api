using System;
using System.Text;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class DbRequest<TCriteria> : IDbRequest<TCriteria>
        where TCriteria : ISearchCriteria
    {
        public IPaging Paging { get; set; }
        public TCriteria Criteria { get; set; }
        public string QueryCriteria { get; set; }

        public DbRequest(
            string query = "",
            int pageIndex = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            Paging = new Paging(pageIndex, pageSize);
            QueryCriteria = query;
            Criteria = query.DeserializeEntity<TCriteria>() ?? Activator.CreateInstance<TCriteria>();
        }

        public DbRequest(
            TCriteria criteria,
            int pageIndex = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            Paging = new Paging(pageIndex, pageSize);
            QueryCriteria = criteria?.SerializeEntity();
            Criteria = criteria;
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
            if (!string.IsNullOrWhiteSpace(QueryCriteria))
            {
                queryParameter.Append($"query={QueryCriteria}&");
            }
            else if (Criteria != null)
            {
                queryParameter.Append($"query={Criteria.SerializeEntity()}&");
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
