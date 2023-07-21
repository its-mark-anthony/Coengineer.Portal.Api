using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    internal abstract class ApprovalEntityCreatorBase
    {
        public abstract IApprovalEntity GetApprovalEntity(EntityType type);
    }
}
