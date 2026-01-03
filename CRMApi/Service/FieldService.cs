using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.EntityFrameworkCore;

namespace CRMApi.Service
{
    public class FieldService: IFieldService
    {
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;

        public FieldService(AppDbContext db, ITenantContext tenant)
        {
            _db = db; _tenant = tenant;
        }

        public async Task<FieldMeta> AddAsync(Guid entityId, CreateFieldDto dto, CancellationToken ct)
        {
            // ensure entity belongs to tenant
            var entity = await _db.Entities
                .FirstOrDefaultAsync(e => e.Id == entityId && e.TenantId == _tenant.Id, ct);
            if (entity == null) throw new KeyNotFoundException("Entity not found");

            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Field name required");

            var exists = await _db.Fields.AnyAsync(f =>
                 f.TenantId == _tenant.Id && f.EntityId == entityId && f.Name == name, ct);
            if (exists) throw new InvalidOperationException("A field with this name already exists in the entity.");

            var field = new FieldMeta
            {
                Id = Guid.NewGuid(),
                TenantId = _tenant.Id,
                EntityId = entityId,
                Name = name,
                Label = dto.Label?.Trim() ?? name,
                DataType = dto.DataType?.Trim().ToLowerInvariant() ?? "text",
                IsRequired = dto.IsRequired,
                SortOrder = dto.SortOrder,
                RowNum = dto.RowNum,
                ColNum = dto.ColNum,
                ColSpan = dto.ColSpan,
                Options = string.IsNullOrWhiteSpace(dto.OptionsJson) ? "[]" : dto.OptionsJson,
                Validation = string.IsNullOrWhiteSpace(dto.ValidationJson) ? "{}" : dto.ValidationJson,
                UiMeta = string.IsNullOrWhiteSpace(dto.UiMetaJson) ? "{}" : dto.UiMetaJson,
                LookupEntityId = dto.LookupEntityId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Fields.Add(field);
            await _db.SaveChangesAsync(ct);
            return field;
        }

        public Task<List<FieldMeta>> ListAsync(Guid entityId, CancellationToken ct) =>
            _db.Fields.Where(f => f.TenantId == _tenant.Id && f.EntityId == entityId)
                .OrderBy(f => f.SortOrder).ThenBy(f => f.Name)
                .ToListAsync(ct);

        public Task<FieldMeta?> GetAsync(Guid entityId, Guid fieldId, CancellationToken ct) =>
            _db.Fields.FirstOrDefaultAsync(f =>
                f.Id == fieldId && f.EntityId == entityId && f.TenantId == _tenant.Id, ct);

        public async Task<FieldMeta> UpdateAsync(Guid entityId, Guid fieldId, UpdateFieldDto dto, CancellationToken ct)
        {
            var field = await GetAsync(entityId, fieldId, ct) ?? throw new KeyNotFoundException("Field not found");
            field.Label = dto.Label?.Trim() ?? field.Label;
            field.IsRequired = dto.IsRequired;
            field.SortOrder = dto.SortOrder;
            field.RowNum = dto.RowNum;
            field.ColNum = dto.ColNum;
            field.ColSpan = dto.ColSpan;
            field.Options = string.IsNullOrWhiteSpace(dto.OptionsJson) ? field.Options : dto.OptionsJson;
            field.Validation = string.IsNullOrWhiteSpace(dto.ValidationJson) ? field.Validation : dto.ValidationJson;
            field.UiMeta = string.IsNullOrWhiteSpace(dto.UiMetaJson) ? field.UiMeta : dto.UiMetaJson;

            await _db.SaveChangesAsync(ct);
            return field;
        }

        public async Task<bool> DeleteAsync(Guid entityId, Guid fieldId, CancellationToken ct)
        {
            var field = await GetAsync(entityId, fieldId, ct);
            if (field == null) return false;
            _db.Fields.Remove(field);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
