using System;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Coengineer.Portal.Core
{
    public static class CoreAuthenticationConfiguration
    {
        public static IServiceCollection ConfigureBaseAuthentication(this IServiceCollection services, Func<CoreAuthenticationOptions> options)
        {
            var authOptions = options();

            services.AddScoped<IUserContext, UserContext>();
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
    }
}
