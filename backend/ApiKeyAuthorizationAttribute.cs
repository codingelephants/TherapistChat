using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TherapistChatAPI;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiKeyAuthorizationAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var securityConfig = configuration.GetSection("Security").Get<SecurityConfig>();
        
        if (securityConfig == null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var apiKeyHeaderName = securityConfig.ApiKeyHeaderName;
        var expectedApiKey = securityConfig.ApiKeyValue;

        if (string.IsNullOrEmpty(expectedApiKey))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue(apiKeyHeaderName, out var apiKeyHeaderValues))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var providedApiKey = apiKeyHeaderValues.FirstOrDefault();
        if (string.IsNullOrEmpty(providedApiKey) || providedApiKey != expectedApiKey)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        await Task.CompletedTask;
    }
}
