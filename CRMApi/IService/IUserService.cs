using CRMApi.Dto;

namespace CRMApi.IService
{
    public interface IUserService
    {
        Task<object> CreateAsync(CreateUserDto dto, CancellationToken ct);
        Task<List<object>> ListAsync(CancellationToken ct);
        Task<object?> GetAsync(Guid id, CancellationToken ct);
        Task<object> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken ct);
        Task UpdateStatusAsync(Guid id, bool isActive, CancellationToken ct);
    }

}
