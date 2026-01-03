using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.EntityFrameworkCore;

namespace CRMApi.Service
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;

        public UserService(AppDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        // ---------------- CREATE USER ----------------
        public async Task<object> CreateAsync(CreateUserDto dto, CancellationToken ct)
        {
            var tenantId = _tenant.Id;

            // Rule 1: Email must be unique per tenant
            var exists = await _db.Users.AnyAsync(
                u => u.Email == dto.Email && u.TenantId == tenantId,
                ct);

            if (exists)
                throw new InvalidOperationException("Email already exists");

            // Rule 2: Role must belong to tenant
            var role = await _db.Roles.FirstOrDefaultAsync(
                r => r.Id == dto.RoleId && r.TenantId == tenantId,
                ct);

            if (role == null)
                throw new InvalidOperationException("Invalid role");

            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Email = dto.Email,
                Name = dto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = dto.RoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);

            return Map(user);
        }

        // ---------------- LIST USERS ----------------
        public async Task<List<object>> ListAsync(CancellationToken ct)
        {
            return await _db.Users
                .Where(u => u.TenantId == _tenant.Id)
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => Map(u))
                .ToListAsync(ct);
        }

        // ---------------- GET USER ----------------
        public async Task<object?> GetAsync(Guid id, CancellationToken ct)
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                u => u.Id == id && u.TenantId == _tenant.Id,
                ct);

            return user == null ? null : Map(user);
        }

        // ---------------- UPDATE USER ----------------
        public async Task<object> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken ct)
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                u => u.Id == id && u.TenantId == _tenant.Id,
                ct);

            if (user == null)
                throw new KeyNotFoundException("User not found");

            // Rule: Role must belong to same tenant
            var roleExists = await _db.Roles.AnyAsync(
                r => r.Id == dto.RoleId && r.TenantId == _tenant.Id,
                ct);

            if (!roleExists)
                throw new InvalidOperationException("Invalid role");

            user.Name = dto.Name;
            user.RoleId = dto.RoleId;

            await _db.SaveChangesAsync(ct);
            return Map(user);
        }

        // ---------------- ACTIVATE / DEACTIVATE ----------------
        public async Task UpdateStatusAsync(Guid id, bool isActive, CancellationToken ct)
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                u => u.Id == id && u.TenantId == _tenant.Id,
                ct);

            if (user == null)
                throw new KeyNotFoundException("User not found");

            user.IsActive = isActive;
            await _db.SaveChangesAsync(ct);
        }

        // ---------------- PRIVATE MAPPER ----------------
        private static object Map(User u) => new
        {
            u.Id,
            u.Email,
            u.Name,
            u.RoleId,
            u.IsActive,
            u.CreatedAt
        };
    }
}
