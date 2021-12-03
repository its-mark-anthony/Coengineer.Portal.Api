using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Coengineer.Portal.BackgroundJob
{
    public interface IBackgroundJobService
    {
        string Enqueue(Expression<Func<Task>> methodCall);
    }
}
