using CRMApi.Dto;

namespace CRMApi.IService
{
    public interface IRoleService
    {
        Task<object> CreateAsync(CreateRoleDto dto, CancellationToken ct);
        Task<List<object>> ListAsync(CancellationToken ct);
        Task<object?> GetAsync(Guid id, CancellationToken ct);
        Task<object> UpdateAsync(Guid id, UpdateRoleDto dto, CancellationToken ct);
        Task DeleteAsync(Guid id, CancellationToken ct);
    }
}
