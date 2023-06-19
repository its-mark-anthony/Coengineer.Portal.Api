using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Net;

namespace Coengineer.Portal.Core
{
    public static class CoreControllerConfiguration
    {
        public static IServiceCollection ConfigureCoreController(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        var jsonOptions = SerializerUtility.GetJsonSerializerOptions(options.JsonSerializerOptions);

                    }).ConfigureApiBehaviorOptions(options =>
                    {
                        options.InvalidModelStateResponseFactory = c =>
                        {
                            var errors = c.ModelState.Values.Where(v => v.Errors.Count > 0)
                                .SelectMany(v => v.Errors)
                                .Select(v =>
                                {
                                    return new Error()
                                    {
                                        Code = ErrorCode.ValidationError,
                                        Message = v.ErrorMessage,
                                    };
                                }).ToList();

                            return new BadRequestObjectResult(new
                            {
                                Errors = errors,
                                Code = HttpStatusCode.BadRequest,
                                Succeeded = false
                            });
                        };
                    });

            return services;
        }
    }
}
