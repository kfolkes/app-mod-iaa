// =============================================================================
// OPA Authorization — Layer 3 of RBAC+OPA per opa-rbac-rules.md
// SECURITY FIX: No auth → 3-layer authorization (Azure RBAC + policies + OPA)
// =============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;
using System.Security.Claims;

namespace eShop.Shared.Authorization;

public class OpaAuthorizationRequirement : IAuthorizationRequirement { }

public class OpaAuthorizationHandler : AuthorizationHandler<OpaAuthorizationRequirement>
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OpaAuthorizationHandler(IHttpClientFactory httpClientFactory)
        => _httpClientFactory = httpClientFactory;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OpaAuthorizationRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext) return;

        var opaInput = new
        {
            method = httpContext.Request.Method,
            path = httpContext.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries),
            roles = context.User.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value),
            user = new { sub = context.User.FindFirst("sub")?.Value }
        };

        var client = _httpClientFactory.CreateClient("OPA");
        var response = await client.PostAsJsonAsync("/v1/data/authz/allow", new { input = opaInput });

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<OpaResponse>();
            if (result?.Result == true)
                context.Succeed(requirement);
        }
    }
}

public record OpaResponse(bool Result);
