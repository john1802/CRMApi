using CRMApi.IService;

namespace CRMApi.Service
{
    public class TenantContext : ITenantContext
    {
        public Guid Id { get; }

        public TenantContext(IHttpContextAccessor accessor)
        {
            var tenantId = accessor.HttpContext?.Items["TenantId"]?.ToString();
            Id = Guid.Parse(tenantId);
        }
    }

}
