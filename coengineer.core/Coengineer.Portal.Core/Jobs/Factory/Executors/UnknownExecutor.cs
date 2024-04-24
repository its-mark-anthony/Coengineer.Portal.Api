using Coengineer.Portal.EventBus;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class UnknownExecutor : JobExecutorBase
    {
        public UnknownExecutor(IEventBus eventBus)
            : base(eventBus)
        {
        }

        protected override JobExecutorConfig GetJobProcessorConfig()
        {
            return new JobExecutorConfig()
            {
                Title = "Unknown",
                Type = JobType.Unknown
            };
        }
    }
}
