using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Core
{
    public static class MessageConfiguration
    {
        public static IServiceCollection ConfigureMessage(this IServiceCollection services, IConfiguration configuration)
        {
            // TODO(apascual): Add common get message implementation
            return services;
        }
    }
}
