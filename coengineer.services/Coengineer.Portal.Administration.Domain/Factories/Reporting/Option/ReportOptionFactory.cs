using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
{
    internal class ReportOptionFactory
    {
        private readonly IDictionary<EntityType, IReportOption> _reportOptions;

        private ReportOptionFactory(IServiceProvider serviceProvider)
        {
            _reportOptions = new Dictionary<EntityType, IReportOption>()
            {
                { EntityType.Timesheet, new TimesheetReportOption(serviceProvider) },
                { EntityType.Timeoff, new TimeoffReportOption(serviceProvider) }
            };
        }

        public static ReportOptionFactory InitializeFactories(IServiceProvider serviceProvider) => new ReportOptionFactory(serviceProvider);

        public IReportOption GetReportOptionFactory(EntityType type)
        {
            var isObtained = _reportOptions.TryGetValue(type, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
