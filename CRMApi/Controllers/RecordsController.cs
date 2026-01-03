using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [ApiController]
    [Route("api/entities/{entityId:guid}/records")]
    public class RecordsController : ControllerBase
    {
        private readonly IRecordService _svc;

        public RecordsController(IRecordService svc)
        {
            _svc = svc;
        }

        // -------------------------------
        // CREATE RECORD
        // -------------------------------
        [HttpPost]
        public async Task<IActionResult> Create(
            Guid entityId,
            [FromBody] CreateRecordDto dto,
            CancellationToken ct)
        {
            var r = await _svc.CreateAsync(entityId, dto.Data, ct);
            return Ok(r);
        }

        // -------------------------------
        // UPDATE RECORD
        // -------------------------------
        [HttpPut("{recordId:guid}")]
        public async Task<IActionResult> Update(
            Guid entityId,
            Guid recordId,
            [FromBody] UpdateRecordDto dto,
            CancellationToken ct)
        {
            var r = await _svc.UpdateAsync(entityId, recordId, dto.Data, ct);
            return Ok(r);
        }

        // -------------------------------
        // LIST ALL RECORDS
        // -------------------------------
        [HttpGet]
        public Task<List<Record>> List(Guid entityId, CancellationToken ct)
            => _svc.ListAsync(entityId, ct);

        // -------------------------------
        // GET A SINGLE RECORD
        // -------------------------------
        [HttpGet("{recordId:guid}")]
        public async Task<IActionResult> Get(
            Guid entityId,
            Guid recordId,
            CancellationToken ct)
        {
            var r = await _svc.GetAsync(entityId, recordId, ct);
            return r == null ? NotFound() : Ok(r);
        }

        // -------------------------------
        // DELETE RECORD
        // -------------------------------
        [HttpDelete("{recordId:guid}")]
        public async Task<IActionResult> Delete(
            Guid entityId,
            Guid recordId,
            CancellationToken ct)
        {
            var ok = await _svc.DeleteAsync(entityId, recordId, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
