using System;
using System.IO;
using System.Reflection;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Coengineer.Portal.Api
{
    public static class FluentValidationConfiguration
    {
        public static IServiceCollection ConfigureFluentValidation(this IServiceCollection services)
        {
            return services
                .AddFluentValidationAutoValidation()
                .AddValidatorsFromAssemblyContaining<ProjectCreateDtoValidator>();
        }
    }
}
