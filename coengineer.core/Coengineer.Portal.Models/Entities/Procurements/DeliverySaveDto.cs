using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class DeliverySaveDto
    {
        public string ContactUserName { get; set; }

        public Guid? ContactUserId { get; set; }

        public string ContactPhone { get; set; }

        public string Instructions { get; set; }

        public Address Address { get; set; }
    }
}
