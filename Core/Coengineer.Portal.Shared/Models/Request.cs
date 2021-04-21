using System;
using System.Text;

namespace Coengineer.Portal.Shared
{
    public class Request<TCriteria> : IDbRequest<TCriteria>
        where TCriteria : ISearchCriteria
    {
        public TCriteria Criteria { get; set; }
        public string QueryCriteria { get; set; }

        public Request(string query = "")
        {
            QueryCriteria = query;
            Criteria = query.DeserializeEntity<TCriteria>() ?? Activator.CreateInstance<TCriteria>();
        }

        public Request(TCriteria criteria)
        {
            QueryCriteria = criteria?.SerializeEntity();
            Criteria = criteria;
        }

        public string ToParameterQueryString(string endpoint)
        {
            return $"{endpoint}?{ToParameterQueryString()}";
        }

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
