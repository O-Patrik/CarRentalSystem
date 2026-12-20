namespace CarRental.Web.Infrastructure.Concurrency;

public sealed class BusinessConcurrencyMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly SemaphoreSlim Gate = new(1, 1);

    public BusinessConcurrencyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await Gate.WaitAsync(context.RequestAborted);

        try
        {
            await _next(context);
        }
        finally
        {
            Gate.Release();
        }
    }
}
