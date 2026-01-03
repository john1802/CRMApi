using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [ApiController]
    [Route("api/entities/{entityId:guid}/fields")]
    public class FieldsController : ControllerBase
    {
        private readonly IFieldService _svc;

        public FieldsController(IFieldService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> Add(Guid entityId, [FromBody] CreateFieldDto dto, CancellationToken ct)
        {
            var f = await _svc.AddAsync(entityId, dto, ct);
            return Ok(f);
        }

        [HttpGet]
        public Task<List<FieldMeta>> List(Guid entityId, CancellationToken ct) =>
            _svc.ListAsync(entityId, ct);

        [HttpGet("{fieldId:guid}")]
        public async Task<IActionResult> Get(Guid entityId, Guid fieldId, CancellationToken ct)
        {
            var f = await _svc.GetAsync(entityId, fieldId, ct);
            return f == null ? NotFound() : Ok(f);
        }

        [HttpPut("{fieldId:guid}")]
        public async Task<IActionResult> Update(Guid entityId, Guid fieldId, [FromBody] UpdateFieldDto dto, CancellationToken ct)
        {
            var f = await _svc.UpdateAsync(entityId, fieldId, dto, ct);
            return Ok(f);
        }

        [HttpDelete("{fieldId:guid}")]
        public async Task<IActionResult> Delete(Guid entityId, Guid fieldId, CancellationToken ct)
        {
            var ok = await _svc.DeleteAsync(entityId, fieldId, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
