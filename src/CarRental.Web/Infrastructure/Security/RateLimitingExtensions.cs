using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace CarRental.Web.Infrastructure.Security;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddWebRateLimiting(
        this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.AddPolicy("LoginProtection", context =>
            {
                var ip = context.Connection
                    .RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetSlidingWindowLimiter(
                    partitionKey: ip,
                    factory: _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.OnRejected = async (context, token) =>
            {
                var response = context.HttpContext.Response;

                response.ContentType =
                    "text/plain; charset=utf-8";

                if (context.Lease.TryGetMetadata(
                    MetadataName.RetryAfter, out var retryAfter))
                {
                    response.Headers["Retry-After"] =
                        Math.Ceiling(retryAfter.TotalSeconds)
                            .ToString(
                                System.Globalization.CultureInfo.InvariantCulture);
                }

                await response.WriteAsync(
                    "Too many login attempts. Please try again later.",
                    token);
            };
        });

        return services;
    }
}
