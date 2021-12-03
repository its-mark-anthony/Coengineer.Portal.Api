using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.BackgroundJob
{
    public interface IBackgroundJobEvent
    {
        void Subscribe(IServiceCollection serviceCollection);
        void Unsubscribe();
    }
}
