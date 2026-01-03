using CRMApi.Dto;
using CRMApi.Entity;

namespace CRMApi.IService
{
    public interface IEntityService
    {
        Task<EntityMeta> CreateAsync(CreateEntityDto dto, CancellationToken ct);
        Task<List<EntityMeta>> ListAsync(CancellationToken ct);
        Task<EntityMeta?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<EntityMeta?> GetBySlugAsync(string slug, CancellationToken ct);
        Task<EntityMeta> UpdateAsync(Guid id, UpdateEntityDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct);
    }
}
