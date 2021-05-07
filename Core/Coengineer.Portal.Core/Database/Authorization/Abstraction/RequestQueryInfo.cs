using System;

namespace Coengineer.Portal.Core
{
    public class RequestQueryInfo<TData>
    {
        public Type QueryType { get; set; }

        public TData Data { get; set; }

        public RequestSecurityBit SecurityBit { get; set; }

        public int TotalCount { get; set; } = 0;

        public RequestQueryInfo(
            Type queryType, 
            TData data,
            RequestSecurityBit securityBit,
            int totalCount)
        {
            QueryType = queryType;
            Data = data;
            SecurityBit = securityBit;
            TotalCount = totalCount;
        }
    }
}
