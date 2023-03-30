using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Coengineer.Portal.Models
{
    public class InvoicePatchDto : IPatchable
    {
        public string Title { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? InvoiceDate { get; set; }

        public Guid? InvoiceToContactId { get; set; }
    }
}
