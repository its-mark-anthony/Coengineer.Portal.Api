using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ModuleDto
    {
        public Guid Id { get; set; }

        public ModuleCode Code { get; set; }

        public string Description { get; set; }
    }
}
