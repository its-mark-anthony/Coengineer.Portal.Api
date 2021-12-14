using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Hangfire;

namespace Coengineer.Portal.BackgroundJob
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public BackgroundJobService(
            IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        } 

        public string Enqueue(Expression<Func<Task>> methodCall)
        {
            return _backgroundJobClient.Enqueue(methodCall);
        }
    }
}
