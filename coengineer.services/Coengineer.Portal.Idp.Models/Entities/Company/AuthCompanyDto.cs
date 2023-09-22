using System;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthCompanyDto
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public bool IsActive { get; set; }
    }
}

