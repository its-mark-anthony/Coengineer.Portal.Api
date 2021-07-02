using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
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
