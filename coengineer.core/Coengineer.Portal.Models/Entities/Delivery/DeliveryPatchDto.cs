using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class DeliveryPatchDto : IPatchable
    {
        public Guid? ContactUserId { get; set; }

        public string ContactUserName { get; set; }

        public string ContactPhone { get; set; }

        public string Instructions { get; set; }

        public Address Address { get; set; }
    }
}
