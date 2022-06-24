using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.ApiClient
{
    internal abstract class ApprovalEntityCreatorBase
    {
        public abstract IApprovalEntity GetApprovalEntity(EntityType type);
    }
}
