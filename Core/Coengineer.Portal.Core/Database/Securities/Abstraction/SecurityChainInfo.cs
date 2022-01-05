using System;

namespace Coengineer.Portal.Core
{
    public class SecurityChainInfo<TData>
    {
        public IUserContextService UserContextService { get; set; }

        public Type QueryType { get; set; }

        public TData Data { get; set; }

        public SecurityChainBit SecurityBit { get; set; }

        public int TotalCount { get; set; } = 0;

        public SecurityChainInfo(
            Type queryType, 
            TData data,
            SecurityChainBit securityBit,
            IUserContextService userContextService,
            int totalCount)
        {
            QueryType = queryType;
            Data = data;
            SecurityBit = securityBit;
            UserContextService = userContextService;
            TotalCount = totalCount;
        }
    }
}
