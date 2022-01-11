using Coengineer.Portal.EventBus;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class AttachmentExecutor : JobExecutorBase
    {
        public AttachmentExecutor(IEventBus eventBus)
            : base(eventBus)
        {
        }

        protected override JobExecutorConfig GetJobProcessorConfig()
        {
            return new JobExecutorConfig()
            {
                Title = "Attachment Process",
                Type = JobType.Attachment
            };
        }
    }
}
