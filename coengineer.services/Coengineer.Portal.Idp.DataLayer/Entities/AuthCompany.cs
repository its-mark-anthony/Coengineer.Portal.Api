using System;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class AuthCompany : DbEntityIdBase
    {
        public Guid TenantId { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public bool IsActive { get; set; }

        // TODO: add company profile later on
        //public virtual CompanyProfile Profile { get; set; }
    }
}

