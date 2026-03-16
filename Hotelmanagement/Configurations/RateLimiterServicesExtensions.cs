using System.Threading.RateLimiting;

namespace Hotelmanagement.Configurations
{
    /// <summary>
    /// RateLimiter Services Extensions
    /// </summary>
    public static class RateLimiterServicesExtensions
    {
        /// <summary>
        /// Rate Limiter Configs
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigRateLimiter(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 100, // Max requests
                            QueueLimit = 0,
                            Window = TimeSpan.FromMinutes(1) // Time window
                        }));

                // Fix: Use ValueTask for OnRejected
                options.OnRejected = (context, cancellationToken) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    return new ValueTask(context.HttpContext.Response.WriteAsync("Too many requests. Please try again later."));
                };
            });


            return services;
        }
    }
}
