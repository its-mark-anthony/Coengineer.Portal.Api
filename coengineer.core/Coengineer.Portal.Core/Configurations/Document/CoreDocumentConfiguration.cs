using Coengineer.Portal.Document;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreDocumentConfiguration
    {
        public static IServiceCollection ConfigureDocument(
            this IServiceCollection services)
        {
            services.AddSingleton<IDocumentOperation, DocumentOperation>(service =>
            {
                var logger = service.GetRequiredService<ILogger<DocumentOperation>>();
                return new DocumentOperation(logger);
            });
            return services;
        }
    }
}
