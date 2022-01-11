using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportExportRequestDto : JobReferenceDto
    {
        /// <summary>
        /// The dynamic request filter based on provided information
        /// </summary>
        public dynamic FilterRequest { get; set; }

        public FileType FileType { get; set; }
    }
}
