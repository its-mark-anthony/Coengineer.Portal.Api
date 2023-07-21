using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
{
    internal class ApprovalEntityCreator : ApprovalEntityCreatorBase
    {
        private readonly IDictionary<EntityType, IApprovalEntity> _approvalEntities;

        private ApprovalEntityCreator(IServiceProvider serviceProvider)
        {
            _approvalEntities = new Dictionary<EntityType, IApprovalEntity>()
            {
                {
                    EntityType.Timesheet, 
                    new TimesheetApprovalEntity(serviceProvider.GetService(typeof(ITimesheetService)) as ITimesheetService) 
                },
                {
                    EntityType.Timeoff,
                    new TimeoffRangeApprovalEntity(serviceProvider.GetService(typeof(ITimeoffService)) as ITimeoffService)
                },
                {
                    EntityType.Procurement,
                    new ProcurementApprovalEntity(serviceProvider.GetService(typeof(IProcurementService)) as IProcurementService)
                },
                {
                    EntityType.Invoice,
                    new InvoiceApprovalEntity(serviceProvider.GetService(typeof(IInvoiceService)) as IInvoiceService)
                }
            };
        }

        public static ApprovalEntityCreator InitializeFactories(IServiceProvider serviceProvider) => new ApprovalEntityCreator(serviceProvider);

        /// <summary>
        /// Gets the approval entity factory
        /// </summary>
        /// <param name="type">Type of approval entity to be obtained</param>
        public override IApprovalEntity GetApprovalEntity(EntityType type)
        {
            var isObtained = _approvalEntities.TryGetValue(type, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
