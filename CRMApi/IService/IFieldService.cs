using CRMApi.Dto;
using CRMApi.Entity;

namespace CRMApi.IService
{
    public interface IFieldService
    {
        Task<FieldMeta> AddAsync(Guid entityId, CreateFieldDto dto, CancellationToken ct);
        Task<List<FieldMeta>> ListAsync(Guid entityId, CancellationToken ct);
        Task<FieldMeta?> GetAsync(Guid entityId, Guid fieldId, CancellationToken ct);
        Task<FieldMeta> UpdateAsync(Guid entityId, Guid fieldId, UpdateFieldDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(Guid entityId, Guid fieldId, CancellationToken ct);
    }
}
