using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ClientDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Address Address { get; set; }
    }
}
