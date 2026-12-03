using Microsoft.AspNetCore.Components.Web;

namespace ThreeCats.Web.Components;

public sealed class GlobalErrorBoundary(
    ILogger<GlobalErrorBoundary> logger) : ErrorBoundary
{
    protected override Task OnErrorAsync(Exception exception)
    {
        logger.LogError(
            exception,
            "Unhandled exception in Blazor component.");

        return Task.CompletedTask;
    }
}
