namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathDto : EntityBaseDto
    {
        public ApprovalPathDto ApprovalPath { get; set; }

        public ModuleDto Module { get; set; }

        public UserDto User { get; set; }
    }
}
