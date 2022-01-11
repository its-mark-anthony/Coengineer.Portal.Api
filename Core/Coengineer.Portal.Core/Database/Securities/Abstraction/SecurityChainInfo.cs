using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class SecurityChainInfo<TData>
    {
        public IUserContext UserContext { get; set; }

        public Type QueryType { get; set; }

        public TData Data { get; set; }

        public SecurityChainBit SecurityBit { get; set; }

        public int TotalCount { get; set; } = 0;

        public SecurityChainInfo(
            Type queryType, 
            TData data,
            SecurityChainBit securityBit,
            IUserContext userContext,
            int totalCount)
        {
            QueryType = queryType;
            Data = data;
            SecurityBit = securityBit;
            UserContext = userContext;
            TotalCount = totalCount;
        }
    }
}
