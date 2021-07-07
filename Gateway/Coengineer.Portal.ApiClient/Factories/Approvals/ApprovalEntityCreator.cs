using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal class ApprovalEntityCreator : ApprovalEntityCreatorBase
    {
        private readonly IDictionary<ModuleCode, IApprovalEntity> _approvalEntities;

        private ApprovalEntityCreator(IServiceProvider serviceProvider)
        {
            _approvalEntities = new Dictionary<ModuleCode, IApprovalEntity>()
            {
                {
                    ModuleCode.Timesheet, 
                    new TimesheetApprovalEntity(serviceProvider.GetService(typeof(IApiTimesheetService)) as IApiTimesheetService) 
                },
                {
                    ModuleCode.Timeoff,
                    new TimeoffRangeApprovalEntity(serviceProvider.GetService(typeof(IApiTimeoffService)) as IApiTimeoffService)
                }
            };
        }

        public static ApprovalEntityCreator InitializeFactories(IServiceProvider serviceProvider) => new ApprovalEntityCreator(serviceProvider);

        /// <summary>
        /// Gets the approval entity factory
        /// </summary>
        /// <param name="type">Type of approval entity to be obtained</param>
        public override IApprovalEntity GetApprovalEntity(ModuleCode type)
        {
            var isObtained = _approvalEntities.TryGetValue(type, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
