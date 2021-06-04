using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal abstract class ApprovalEntityCreatorBase
    {
        public abstract IApprovalEntity GetApprovalEntity(ModuleCode type);
    }
}
