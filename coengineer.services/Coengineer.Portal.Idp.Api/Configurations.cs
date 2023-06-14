using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace Coengineer.Portal.Idp.Api
{
    public static class ConfigurationExtensions
    {
        public static IServiceCollection ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(option =>
                        SerializerUtility.GetJsonSerializerOptions(option.JsonSerializerOptions));
            return services;
        }

        public static IServiceCollection ConfigureLogging(this IServiceCollection services)
        {
            services.AddLogging(builder =>
            {
                builder.SetMinimumLevel(LogLevel.Trace);
                builder.AddFilter("Microsoft", LogLevel.Warning);
                builder.AddFilter("System", LogLevel.Error);
                builder.AddFilter("Engine", LogLevel.Warning);
            });
            return services;
        }

        public static IServiceCollection ConfigureAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(Program));
            return services;
        }

        public static IServiceCollection ConfigureCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(
                    ApiConstants.CorsPolicyName,
                    builder =>
                    {
                        builder.SetIsOriginAllowed((origin) => { return true; });
                        builder.AllowAnyMethod();
                        builder.AllowAnyHeader();
                        builder.AllowCredentials();
                    });
            });
            return services;
        }

        public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.AddSingleton<IDbConnectionService, DbConnectionService>(
                config => new DbConnectionService()
                {
                    Host = secretsConfig.DbHost,
                    Port = Convert.ToUInt16(secretsConfig.DbPort),
                    Database = "portal-authentication",
                    User = secretsConfig.DbUser,
                    Password = secretsConfig.DbPassword
                }
            );
            services.AddTransient(provider =>
            {
                var dbConnectionService = provider.GetRequiredService<IDbConnectionService>();
                return new AuthDbContext(dbConnectionService);
            });

            services.AddScoped<IMigrationService, MigrationService>();
            services.BuildServiceProvider().GetService<IMigrationService>().StartDatabaseMigration();
            return services;
        }

        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            // Authentication settings for setting up users
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddCookie(IdentityConstants.ApplicationScheme, o =>
                {
                    o.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = SecurityStampValidator.ValidatePrincipalAsync
                    };
                })
                .AddCookie(IdentityConstants.ExternalScheme, o =>
                {
                    o.Cookie.Name = IdentityConstants.ExternalScheme;
                    o.ExpireTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddCookie(IdentityConstants.TwoFactorRememberMeScheme, o =>
                {
                    o.Cookie.Name = IdentityConstants.TwoFactorRememberMeScheme;
                    o.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = SecurityStampValidator.ValidateAsync<ITwoFactorSecurityStampValidator>
                    };
                })
                .AddCookie(IdentityConstants.TwoFactorUserIdScheme, o =>
                {
                    o.Cookie.Name = IdentityConstants.TwoFactorUserIdScheme;
                    o.ExpireTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        RequireSignedTokens = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretsConfig.JwtPublicKey)),

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ValidateIssuer = true,
                        ValidIssuer = secretsConfig.JwtValidIssuer,

                        ValidateAudience = true,
                        ValidAudience = secretsConfig.JwtValidAudience
                    };
                });

            // Setting up identity for the Identity Library
            // For Reference: https://stackoverflow.com/questions/55361533/addidentity-vs-addidentitycore
            services.AddIdentityCore<ApplicationUser>(setup =>
            {
                setup.Password.RequiredLength = 8;
                setup.Password.RequireDigit = true;
                setup.Password.RequireNonAlphanumeric = true;
                setup.Password.RequireLowercase = true;
                setup.Password.RequireUppercase = true;
                setup.User.RequireUniqueEmail = true;
                setup.SignIn.RequireConfirmedEmail = true;
                setup.SignIn.RequireConfirmedPhoneNumber = false;
            })
            .AddRoles<ApplicationRole>()
            .AddSignInManager<SignInManager<ApplicationUser>>()
            .AddUserManager<UserManager<ApplicationUser>>()
            .AddClaimsPrincipalFactory<UserClaimsPrincipalFactory<ApplicationUser, ApplicationRole>>()
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();

            return services;
        }

        public static IServiceCollection ConfigureResponseCompression(this IServiceCollection services)
        {
            services.AddResponseCompression(options =>
            {
                options.MimeTypes = new[]
                {
                    "text/plain",
                    "text/html",
                    "application/xml",
                    "text/xml",
                    "application/json",
                    "text/json",
                };
            });
            return services;
        }

        public static IServiceCollection ConfigureEntityServices(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.AddScoped<ITokenService, TokenService>(
                config => new TokenService()
                {
                    JwtValidIssuer = secretsConfig.JwtValidIssuer,
                    JwtValidAudience = secretsConfig.JwtValidAudience,
                    JwtExpiryDays = secretsConfig.JwtExpiryDays,
                    JwtPrivateKey = secretsConfig.JwtPrivateKey,
                    JwtPublicKey = secretsConfig.JwtPublicKey
                }
            );
            services.RegisterScopedServices<IRootService>("Coengineer.Portal.Idp.Domain");
            return services;
        }
    }
}
