using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CRMApi.Service
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;

        public RoleService(AppDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        // -------- CREATE ROLE --------
        public async Task<object> CreateAsync(CreateRoleDto dto, CancellationToken ct)
        {
            var exists = await _db.Roles.AnyAsync(
                r => r.Name == dto.Name && r.TenantId == _tenant.Id,
                ct);

            if (exists)
                throw new InvalidOperationException("Role already exists");

            var role = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = _tenant.Id,
                Name = dto.Name,
                Metadata = dto.Metadata != null
                    ? JsonSerializer.Serialize(dto.Metadata)
                    : "{}"
            };

            _db.Roles.Add(role);
            await _db.SaveChangesAsync(ct);

            return Map(role);
        }

        // -------- LIST ROLES --------
        public async Task<List<object>> ListAsync(CancellationToken ct)
        {
            return await _db.Roles
                .Where(r => r.TenantId == _tenant.Id)
                .OrderBy(r => r.Name)
                .Select(r => Map(r))
                .ToListAsync(ct);
        }

        // -------- GET ROLE --------
        public async Task<object?> GetAsync(Guid id, CancellationToken ct)
        {
            var role = await _db.Roles
                .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenant.Id, ct);

            return role == null ? null : Map(role);
        }

        // -------- UPDATE ROLE --------
        public async Task<object> UpdateAsync(Guid id, UpdateRoleDto dto, CancellationToken ct)
        {
            var role = await _db.Roles
                .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenant.Id, ct);

            if (role == null)
                throw new KeyNotFoundException("Role not found");

            role.Name = dto.Name;
            role.Metadata = dto.Metadata != null
                ? JsonSerializer.Serialize(dto.Metadata)
                : role.Metadata;

            await _db.SaveChangesAsync(ct);
            return Map(role);
        }

        // -------- DELETE ROLE --------
        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            var role = await _db.Roles
                .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == _tenant.Id, ct);

            if (role == null)
                throw new KeyNotFoundException("Role not found");

            // Prevent deleting role in use
            var inUse = await _db.Users.AnyAsync(
                u => u.RoleId == id && u.TenantId == _tenant.Id,
                ct);

            if (inUse)
                throw new InvalidOperationException("Role is assigned to users");

            _db.Roles.Remove(role);
            await _db.SaveChangesAsync(ct);
        }

        private static object Map(Role r) => new
        {
            r.Id,
            r.Name,
            r.Metadata
        };
    }
}
