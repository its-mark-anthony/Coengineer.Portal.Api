using Coengineer.Portal.Models;

namespace Coengineer.Portal.JobCore
{
    public static class JobProcessorDirector
    {
        public static JobTaskSaveDto ConstructJobTask(IJobProcessor jobProcessor)
        {
            if (jobProcessor is not JobTaskProcessor jobtasksProcessor) { return null; }
            return jobtasksProcessor.BuildJobTask();
        }
    }
}
