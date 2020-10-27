namespace Coengineer.Portal.Models.Entities.User
{
    public class UserModuleApprovalPathDto : EntityBaseDto
    {
        public ApprovalPathDto ApprovalPath { get; set; }

        public ModuleDto Module { get; set; }

        public UserDto User { get; set; }
    }
}
