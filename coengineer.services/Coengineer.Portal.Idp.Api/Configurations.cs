using System;
using System.Text;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Domain;
using Coengineer.Portal.Idp.Shared;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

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
                    AuthConstants.CorsPolicyName,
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
            services.AddHttpContextAccessor();
            services.AddScoped<IUserContext, UserContextService>();

            services.AddSingleton<IDbConfig, DbConfigBase>(
                config => new DbConfigBase()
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
                var dbConfig = provider.GetRequiredService<IDbConfig>();
                var userContext = provider.GetRequiredService<IUserContext>();
                return new AuthDbContext(dbConfig, userContext);
            });

            services.AddTransient<IDbMigration, AuthDbMigration>();
            services.BuildServiceProvider().GetService<IDbMigration>().ExecuteMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.Idp.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.Idp.DataLayer");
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
            services.AddIdentityCore<AuthUser>(setup =>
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
            .AddRoles<AuthRole>()
            .AddSignInManager<SignInManager<AuthUser>>()
            .AddUserManager<UserManager<AuthUser>>()
            .AddClaimsPrincipalFactory<UserClaimsPrincipalFactory<AuthUser, AuthRole>>()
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
