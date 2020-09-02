using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ExportReportResponseDto
    {
        public string FileName { get; set; }

        public FileType FileType { get; set; }

        public byte[] Content { get; set; }
    }
}
