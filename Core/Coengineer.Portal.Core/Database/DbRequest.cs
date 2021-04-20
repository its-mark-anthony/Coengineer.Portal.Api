using System;
using System.Text;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class DbRequest<TCriteria> : IDbRequest<TCriteria>
        where TCriteria : ISearchCriteria
    {
        public TCriteria Criteria { get; set; }
        public string QueryCriteria { get; set; }

        public DbRequest(
            string query = "")
        {
            QueryCriteria = query;
            Criteria = query.DeserializeEntity<TCriteria>() ?? Activator.CreateInstance<TCriteria>();
        }

        public DbRequest(
            TCriteria criteria)
        {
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

            return queryParameter.ToString();
        }
    }
}
