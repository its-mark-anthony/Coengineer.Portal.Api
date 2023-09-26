using System;

namespace Coengineer.Portal.Core
{
    public interface IDbTenant
    {
        public Guid TenantId { get; set; }
    }
}
