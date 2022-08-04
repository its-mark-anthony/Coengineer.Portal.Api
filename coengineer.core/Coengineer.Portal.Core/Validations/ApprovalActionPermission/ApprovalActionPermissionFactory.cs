using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ApprovalActionPermissionFactory
    {
        private readonly IDictionary<EntityType, IApprovalActionPermission> _approvalActionPermissions;

        private ApprovalActionPermissionFactory()
        {
            _approvalActionPermissions = new Dictionary<EntityType, IApprovalActionPermission>()
            {
                { EntityType.Timesheet, new TimesheetActionPermission() },
                { EntityType.Timeoff, new TimeoffActionPermission() },
                { EntityType.Procurement, new ProcurementActionPermission() },
                { EntityType.Invoice, new InvoiceActionPermission() },
            };
        }

        public static ApprovalActionPermissionFactory InitializeFactories() => new();

        public IApprovalActionPermission GetFactory(EntityType entityType)
        {
            var isObtained = _approvalActionPermissions.TryGetValue(entityType, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
