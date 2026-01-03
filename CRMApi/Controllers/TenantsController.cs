using CRMApi.Dto;
using CRMApi.Entity;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TenantsController(AppDbContext db)
        {
            _db = db;
        }

        // CREATE TENANT
        [HttpPost]
        public async Task<IActionResult> CreateTenant(CreateTenantDto dto)
        {
            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                SubDomain = dto.Subdomain,
                CreatedAt = DateTime.UtcNow
            };

            _db.Tenants.Add(tenant);
            await _db.SaveChangesAsync();

            // Create default Admin role for this tenant
            var role = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Name = "Admin",
                Metadata = "{}"
            };

            _db.Roles.Add(role);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                tenant.Id,
                tenant.Name,
                tenant.SubDomain,
                roleId = role.Id
            });
        }
    }
}
