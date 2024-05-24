namespace Coengineer.Portal.Models
{
    public class ProjectDetailsDto : ProjectDto
    {
        public ClientDto Client { get; set; }

        public ProjectContactDto ProjectContact { get; set; }

        public ProjectContactDto AccountContact { get; set; }

        public string Abn { get; set; }

        public string TradingAs { get; set; }

        public UserDto ProjectManager { get; set; }

        public UserDto PrincipalEngineer { get; set; }

        public ApprovalPathDetailsDto PoApprovalPath { get; set; }

        public ApprovalPathDetailsDto TsModuleApprovalPath { get; set; }

        public decimal InvoiceThreshold { get; set; }

        public decimal ProcurementThreshold { get; set; }
    }
}