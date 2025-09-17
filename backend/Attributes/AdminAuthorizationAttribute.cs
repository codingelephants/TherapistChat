using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TherapistChatAPI.Application.Interfaces;

namespace TherapistChatAPI.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AdminAuthorizationAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var adminService = context.HttpContext.RequestServices.GetRequiredService<IAdminService>();
        
        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (string.IsNullOrEmpty(token))
        {
            context.Result = new UnauthorizedObjectResult(new { error = "Token is required" });
            return;
        }

        var isValid = await adminService.ValidateTokenAsync(token);
        if (!isValid)
        {
            context.Result = new UnauthorizedObjectResult(new { error = "Invalid token" });
            return;
        }
    }
}




