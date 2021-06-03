using Coengineer.Portal.EventBus;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.JobCore
{
    public class ApprovalHistoryExecutor : JobExecutorBase
    {
        public ApprovalHistoryExecutor(IEventBus eventBus)
            :base(eventBus)
        {
        }

        protected override JobExecutorConfig GetJobProcessorConfig()
        {
            return new JobExecutorConfig()
            {
                Title = "Approval Process",
                Type = JobType.Approval
            };
        }
    }
}
