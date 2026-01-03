using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CRMApi.Service
{
    public class RecordService : IRecordService
    {
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;

        public RecordService(AppDbContext db, ITenantContext tenant)
        {
            _db = db;
            _tenant = tenant;
        }

        public async Task<List<object>> GetLookupListAsync(Guid entityId, CancellationToken ct)
        {
            var rows = await _db.Records
                .Where(r => r.EntityId == entityId && r.TenantId == _tenant.Id)
                .Select(r => new { r.Id, r.Data }) // Data is string mapped to jsonb
                .ToListAsync(ct);

            var result = new List<object>(rows.Count);
            foreach (var r in rows)
            {
                string? name = null;
                try
                {
                    using var doc = JsonDocument.Parse(r.Data);
                    if (doc.RootElement.TryGetProperty("name", out var nameProp) &&
                        nameProp.ValueKind == JsonValueKind.String)
                    {
                        name = nameProp.GetString();
                    }
                }
                catch { /* ignore malformed json */ }

                result.Add(new { id = r.Id, name = name ?? r.Id.ToString() });
            }

            return result;
        }

        // -----------------------------------------
        // CREATE RECORD
        // -----------------------------------------
        public async Task<Record> CreateAsync(Guid entityId, Dictionary<string, object> data, CancellationToken ct)
        {
            var fields = await _db.Fields
                .Where(f => f.EntityId == entityId && f.TenantId == _tenant.Id)
                .ToListAsync(ct);

            ValidateRecordData(fields, data);

            var record = new Record
            {
                Id = Guid.NewGuid(),
                TenantId = _tenant.Id,
                EntityId = entityId,
                Data = JsonSerializer.Serialize(data),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Records.Add(record);
            await _db.SaveChangesAsync(ct);
            return record;
        }

        // -----------------------------------------
        // UPDATE RECORD
        // -----------------------------------------
        public async Task<Record> UpdateAsync(Guid entityId, Guid recordId, Dictionary<string, object> data, CancellationToken ct)
        {
            var record = await _db.Records
                .FirstOrDefaultAsync(r => r.Id == recordId && r.EntityId == entityId && r.TenantId == _tenant.Id, ct);

            if (record == null)
                throw new KeyNotFoundException("Record not found");

            var fields = await _db.Fields
                .Where(f => f.EntityId == entityId && f.TenantId == _tenant.Id)
                .ToListAsync(ct);

            ValidateRecordData(fields, data);

            record.Data = JsonSerializer.Serialize(data);
            record.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return record;
        }

        // -----------------------------------------
        // GET RECORD
        // -----------------------------------------
        public Task<Record?> GetAsync(Guid entityId, Guid recordId, CancellationToken ct)
        {
            return _db.Records.FirstOrDefaultAsync(
                r => r.Id == recordId && r.EntityId == entityId && r.TenantId == _tenant.Id,
                ct);
        }

        // -----------------------------------------
        // LIST RECORDS
        // -----------------------------------------
        public Task<List<Record>> ListAsync(Guid entityId, CancellationToken ct)
        {
            return _db.Records
                .Where(r => r.EntityId == entityId && r.TenantId == _tenant.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(ct);
        }

        // -----------------------------------------
        // DELETE RECORD
        // -----------------------------------------
        public async Task<bool> DeleteAsync(Guid entityId, Guid recordId, CancellationToken ct)
        {
            var record = await GetAsync(entityId, recordId, ct);
            if (record == null) return false;

            _db.Records.Remove(record);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        // -----------------------------------------
        // VALIDATION LOGIC
        // -----------------------------------------
        private void ValidateRecordData(List<FieldMeta> fields, Dictionary<string, object> data)
        {
            foreach (var field in fields)
            {
                data.TryGetValue(field.Name, out var value);

                // Required check
                if (field.IsRequired && (value == null || string.IsNullOrWhiteSpace(value.ToString())))
                    throw new ArgumentException($"Field '{field.Label}' is required");

                if (value == null) continue;

                // Type validation
                switch (field.DataType)
                {
                    case "number":
                        if (!decimal.TryParse(value.ToString(), out _))
                            throw new ArgumentException($"Field '{field.Label}' must be a valid number");
                        break;

                    case "date":
                        if (!DateTime.TryParse(value.ToString(), out _))
                            throw new ArgumentException($"Field '{field.Label}' must be a valid date");
                        break;

                    case "lookup":
                        // must be valid GUID
                        if (!Guid.TryParse(value.ToString(), out _))
                            throw new ArgumentException($"Field '{field.Label}' must be a valid lookup ID");
                        break;
                }
            }
        }
    }
}

