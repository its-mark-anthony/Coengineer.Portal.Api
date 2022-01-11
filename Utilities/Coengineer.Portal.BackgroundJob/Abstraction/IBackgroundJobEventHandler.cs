using System.Threading.Tasks;

namespace Coengineer.Portal.BackgroundJob
{
    public interface IBackgroundJobEventHandler<in TBackgroundEvent> : IBackgroundJobEventHandler
        where TBackgroundEvent : BackgroundJobEvent
    {
        Task HandleAsync(TBackgroundEvent @event);
    }

    public interface IBackgroundJobEventHandler
    {
    }
}
