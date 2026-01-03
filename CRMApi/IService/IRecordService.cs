using CRMApi.Entity;

namespace CRMApi.IService
{
    public interface IRecordService
    {
        Task<List<object>> GetLookupListAsync(Guid entityId, CancellationToken ct);
        Task<Record> CreateAsync(Guid entityId, Dictionary<string, object> data, CancellationToken ct);
        Task<Record> UpdateAsync(Guid entityId, Guid recordId, Dictionary<string, object> data, CancellationToken ct);
        Task<Record?> GetAsync(Guid entityId, Guid recordId, CancellationToken ct);
        Task<List<Record>> ListAsync(Guid entityId, CancellationToken ct);
        Task<bool> DeleteAsync(Guid entityId, Guid recordId, CancellationToken ct);
    }
}
