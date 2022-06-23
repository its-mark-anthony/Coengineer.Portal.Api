using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Coengineer.Portal.Shared;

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

        [Required(ErrorMessage = "Address information is required.")]
        public Address Address { get; set; }
    }
}
