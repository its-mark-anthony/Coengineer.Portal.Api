using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ExportReportRequestDto
    {
        public dynamic Data { get; set; }

        public FileType FileType { get; set; }
    }
}
