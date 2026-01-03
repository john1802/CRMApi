namespace CRMApi
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();

            if (path.StartsWith("/api/tenants"))
            {
                await _next(context);
                return;
            }

            if (path.StartsWith("/swagger") || path.StartsWith("/api-docs"))
            {
                await _next(context);
                return;
            }

            string tenantId = null;

            if (context.User.Identity?.IsAuthenticated ?? false)
            {
                tenantId = context.User.FindFirst("tenantId")?.Value;
            }

            if (string.IsNullOrEmpty(tenantId))
            {
                tenantId = context.Request.Headers["X-Tenant-Id"].ToString();
            }

            if (string.IsNullOrEmpty(tenantId))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Tenant Id Missing");
                return;
            }

            context.Items["TenantId"] = tenantId;

            await _next(context);
        }
    }

}
