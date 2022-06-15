using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceItemsCriteriaDto : BaseFilterCriteria
    {
        public Guid? InvoiceId { get; set; }
    }
}
