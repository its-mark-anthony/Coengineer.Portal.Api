using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System;
using System.Linq;
using System.Net;

namespace Coengineer.Portal.Core
{
    public static class CoreControllerConfiguration
    {
        public static IServiceCollection ConfigureCoreController(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddMvcOptions(options =>
                    {
                        TypeDescriptor.AddAttributes(typeof(DateOnly), new TypeConverterAttribute(typeof(DateOnlyTypeConverter)));
                    })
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
                                    return new Error(ErrorCode.ValidationError, v.ErrorMessage);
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
