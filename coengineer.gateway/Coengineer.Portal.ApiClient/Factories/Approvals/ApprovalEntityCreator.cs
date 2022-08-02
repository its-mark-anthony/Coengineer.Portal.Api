using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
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
                    new TimesheetApprovalEntity(serviceProvider.GetService(typeof(IApiTimesheetService)) as IApiTimesheetService) 
                },
                {
                    EntityType.Timeoff,
                    new TimeoffRangeApprovalEntity(serviceProvider.GetService(typeof(IApiTimeoffService)) as IApiTimeoffService)
                },
                {
                    EntityType.Procurement,
                    new ProcurementApprovalEntity(serviceProvider.GetService(typeof(IApiProcurementService)) as IApiProcurementService)
                },
                {
                    EntityType.Invoice,
                    new InvoiceApprovalEntity(serviceProvider.GetService(typeof(IApiInvoiceService)) as IApiInvoiceService)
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
