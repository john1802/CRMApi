using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.EntityFrameworkCore;

namespace CRMApi.Service
{
    public class EntityService: IEntityService
    {
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;

        public EntityService(AppDbContext db, ITenantContext tenant)
        {
            _db = db; _tenant = tenant;
        }

        public async Task<EntityMeta> CreateAsync(CreateEntityDto dto, CancellationToken ct)
        {
            var slug = dto.Slug?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(slug))
                throw new ArgumentException("Name and Slug are required");

            var exists = await _db.Entities
                .AnyAsync(e => e.TenantId == _tenant.Id && e.Slug == slug, ct);
            if (exists) throw new InvalidOperationException("Slug already exists for this tenant.");

            var entity = new EntityMeta
            {
                Id = Guid.NewGuid(),
                TenantId = _tenant.Id,
                Name = dto.Name.Trim(),
                Slug = slug,
                Config = string.IsNullOrWhiteSpace(dto.ConfigJson) ? "{}" : dto.ConfigJson,
                CreatedAt = DateTime.UtcNow
            };

            _db.Entities.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public Task<List<EntityMeta>> ListAsync(CancellationToken ct) =>
            _db.Entities.Where(e => e.TenantId == _tenant.Id)
               .OrderBy(e => e.Name).ToListAsync(ct);

        public Task<EntityMeta?> GetByIdAsync(Guid id, CancellationToken ct) =>
            _db.Entities.FirstOrDefaultAsync(e => e.Id == id && e.TenantId == _tenant.Id, ct);

        public Task<EntityMeta?> GetBySlugAsync(string slug, CancellationToken ct)
        {
            slug = slug?.Trim().ToLowerInvariant();
            return _db.Entities.FirstOrDefaultAsync(e => e.TenantId == _tenant.Id && e.Slug == slug, ct);
        }

        public async Task<EntityMeta> UpdateAsync(Guid id, UpdateEntityDto dto, CancellationToken ct)
        {
            var entity = await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Entity not found");
            entity.Name = dto.Name?.Trim() ?? entity.Name;
            entity.Config = string.IsNullOrWhiteSpace(dto.ConfigJson) ? entity.Config : dto.ConfigJson;
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            var entity = await GetByIdAsync(id, ct);
            if (entity == null) return false;
            _db.Entities.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
