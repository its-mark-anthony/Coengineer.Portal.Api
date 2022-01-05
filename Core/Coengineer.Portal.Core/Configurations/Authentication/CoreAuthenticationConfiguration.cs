using System;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Coengineer.Portal.Core
{
    public static class CoreAuthenticationConfiguration
    {
        public static IServiceCollection ConfigureCoreAuthentication(this IServiceCollection services, Func<CoreAuthenticationOptions> options)
        {
            var authOptions = options();

            services.AddScoped<IUserContextService, UserContextService>();
            services.AddScoped<IClaimsTransformation, ClaimsTransformation>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        RequireSignedTokens = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authOptions.JwtPublicKey)),

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ValidateIssuer = true,
                        ValidIssuer = authOptions.JwtValidIssuer,

                        ValidateAudience = true,
                        ValidAudience = authOptions.JwtValidAudience
                    };
                });
            return services;
        }

        public static IApplicationBuilder UseCoreAuthentication(this IApplicationBuilder builder, string jwtCookieName)
        {
            builder.UseMiddleware<HttpOnlyMiddleware>(jwtCookieName);
            builder.UseMiddleware<HttpUserContextMiddleware>(); // This is only applicable for microservices
            builder.UseAuthentication();
            builder.UseAuthorization();

            return builder;
        }
    }
}
