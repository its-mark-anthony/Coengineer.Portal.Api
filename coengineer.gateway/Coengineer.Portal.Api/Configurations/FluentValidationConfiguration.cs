using Coengineer.Portal.Models;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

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
