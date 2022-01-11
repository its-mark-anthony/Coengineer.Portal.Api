using Coengineer.Portal.EventBus;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ReportExecutor : JobExecutorBase
    {
        public ReportExecutor(IEventBus eventBus)
            : base(eventBus)
        {
        }

        protected override JobExecutorConfig GetJobProcessorConfig()
        {
            return new JobExecutorConfig()
            {
                Title = "Report Generate Process",
                Type = JobType.ReportAttachment
            };
        }
    }
}
