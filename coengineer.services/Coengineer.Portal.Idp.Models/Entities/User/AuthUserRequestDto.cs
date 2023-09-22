using System;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthUserRequestDto : GenerateConfirmEmailRequestDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }

        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }
    }
}
