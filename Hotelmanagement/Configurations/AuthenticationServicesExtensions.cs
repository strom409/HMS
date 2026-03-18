using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace Hotelmanagement.Configurations
{
    /// <summary>
    /// Authentication Services Extensions
    /// </summary>
    public static class AuthenticationServicesExtensions
    {
        /// <summary>
        /// Authentication Configs
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.IncludeErrorDetails = true;
                options.SaveToken = true;
                // options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JWT:ValidIssuer"],
                    ValidAudience = configuration["JWT:ValidAudience"],
#pragma warning disable CS8604 // Possible null reference argument.
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"])),
#pragma warning restore CS8604 // Possible null reference argument.

                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        //context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        //context.Response.ContentType = "application/json";
                        var result = JsonConvert.SerializeObject(new { status = false, message = "User is not authenticated." });
                        return context.Response.WriteAsync(result);
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        //context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        //context.Response.ContentType = "application/json";
                        var result = JsonConvert.SerializeObject(new { status = false, message = "User is not authenticated." });
                        return context.Response.WriteAsync(result);
                    },
                    OnForbidden = context =>
                    {
                        //context.Response.StatusCode = StatusCodes.Status403Forbidden;
                       // context.Response.ContentType = "application/json";
                        var result = JsonConvert.SerializeObject(new { status = false, message = "User is not authorized to access this resource." });
                        return context.Response.WriteAsync(result);
                    }
                };
            });

            return services;
        }

        /// <summary>
        /// Authorization Policies
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorizationBuilder()
                // Policy that allows superadmin role only
                .AddPolicy("SuperAdminPolicy", policy =>
                    policy.RequireRole("SuperAdmin"))
                // Policy that allows admin role only
                .AddPolicy("AdminPolicy", policy =>
                    policy.RequireRole("Admin"))
                // Policy that allows superadmin and admin role only
                .AddPolicy("SuperAndAdminPolicy", policy =>
                    policy.RequireRole("Admin", "SuperAdmin"))

                // Policy that allows employee role only
                .AddPolicy("UserPolicy", policy =>
                    policy.RequireRole("User"))
                // Policy that allows customer role only
                .AddPolicy("CustomerPolicy", policy =>
                    policy.RequireRole("Customer"))

                // Policy that allows only authenticate users
                .AddPolicy("AllRoles", policy =>
                    policy.RequireAuthenticatedUser());

            return services;
        }

    }
}
