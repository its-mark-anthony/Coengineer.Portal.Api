using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class DeliverySaveDto
    {
        [DefaultValue(null)]
        public Guid? Id { get; set; }

        [DefaultValue(null)]
        public Guid? ContactUserId { get; set; }

        public string ContactUserName { get; set; }

        public string ContactPhone { get; set; }

        public string Instructions { get; set; }

        public AddressSaveDto Address { get; set; }
    }
}
