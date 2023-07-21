using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Administration.Domain
{
    public class ReportGenerateFactory
    {
        private readonly ReportDetailsDto _reportDetails;
        private readonly IDictionary<EntityType, IReportGenerate> _reportGenerateMap;

        private ReportGenerateFactory(
            IServiceProvider serviceProvider, 
            ReportDetailsDto reportDetails, 
            ReportGenerateRequestDto requestPayload)
        {
            _reportDetails = reportDetails;
            _reportGenerateMap = new Dictionary<EntityType, IReportGenerate>()
            {
                {
                    EntityType.Timesheet,
                    new TimesheetReportGenerate(serviceProvider, reportDetails, requestPayload)
                },
                {
                    EntityType.Timeoff,
                    new TimeoffReportGenerate(serviceProvider, reportDetails, requestPayload)
                },
                {
                    EntityType.Task,
                    new ProjectBudgetReportGenerate(serviceProvider, reportDetails, requestPayload)
                },
                {
                    EntityType.Procurement,
                    new ProjectProcurementReportGenerate(serviceProvider, reportDetails, requestPayload)
                },
                {
                    EntityType.Invoice,
                    new ProjectInvoiceReportGenerate(serviceProvider, reportDetails, requestPayload)
                }
            };
        }

        public static ReportGenerateFactory InitializeFactories(
            IServiceProvider serviceProvider, ReportDetailsDto reportDetails, ReportGenerateRequestDto requestPayload) => 
            new ReportGenerateFactory(serviceProvider, reportDetails, requestPayload);

        public IReportGenerate GetReportGenerateFactory()
        {
            var isObtained = _reportGenerateMap.TryGetValue(_reportDetails.EntityType, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
