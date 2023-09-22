using System;

namespace Coengineer.Portal.Core.Database.Filters
{
    public interface IDbTenant
    {
        public Guid TenantId { get; set; }
    }
}
