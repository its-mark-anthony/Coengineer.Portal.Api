using System;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public class JobUserContext : UserContextBase, IUserContext
    {
        public void Assign(JobUserContextModel contextModel)
        {
            if (contextModel == null) return;

            UserId = contextModel.UserId;
            TenantId = contextModel.TenantId;
            CompanyId = contextModel.CompanyId;

            var listNames = contextModel.FullName
                .Split(GlobalConstants.SeparatorComma)
                .ToList();
            if (!listNames.IsNullOrEmpty())
            {
                FirstName = listNames[0];
                LastName = listNames.Count > 1 ? listNames[1] : string.Empty;
            }
        }
    }

    public class JobUserContextModel
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
        public string FullName { get; set; }
    }
}
