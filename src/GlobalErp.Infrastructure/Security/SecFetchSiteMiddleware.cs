using Microsoft.AspNetCore.Http;

namespace GlobalErp.Infrastructure.Security;

/// <summary>
/// Rejects cross-site state-changing requests that send Sec-Fetch-Site other than same-origin/none.
/// Requests that omit the header are allowed (non-browser clients).
/// </summary>
public class SecFetchSiteMiddleware
{
    private static readonly HashSet<string> SafeMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "GET", "HEAD", "OPTIONS", "TRACE"
    };

    private readonly RequestDelegate _next;

    public SecFetchSiteMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!SafeMethods.Contains(context.Request.Method)
            && context.Request.Headers.TryGetValue("Sec-Fetch-Site", out var site))
        {
            var value = site.ToString();
            if (!string.Equals(value, "same-origin", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(value, "none", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Cross-site state-changing request blocked.");
                return;
            }
        }

        await _next(context);
    }
}
