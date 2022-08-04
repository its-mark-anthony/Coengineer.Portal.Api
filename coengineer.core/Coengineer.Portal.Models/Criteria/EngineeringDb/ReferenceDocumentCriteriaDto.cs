using System;

namespace Coengineer.Portal.Models
{
    public class ReferenceDocumentCriteriaDto : BaseFilterCriteria
    {
        public Guid? ReferenceDocumentTypeId { get; set; }
    }
}