using System;
using System.Collections.Generic;
using Coengineer.Portal.Idp.Models.Enums;

namespace Coengineer.Portal.Idp.Models
{
    public class AuthApplicationDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string NormalizedName { get; set; }

        public ApplicationBit Code { get; set; }

        public ICollection<AuthApplicationEnvironmentDto> Environments { get; set; }
    }
}

