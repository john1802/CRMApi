using CRMApi.Dto;
using CRMApi.Entity;
using CRMApi.IService;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [ApiController]
    [Route("api/entities")]
    public class EntitiesController : ControllerBase
    {
        private readonly IEntityService _svc;
        private readonly IFieldService _fields;
        private readonly ITenantContext _tenant;
        private readonly IRecordService _records;

        public EntitiesController(IEntityService svc, IFieldService fields, ITenantContext tenant, IRecordService records)
        {
            _svc = svc; _fields = fields; _tenant = tenant;
            _records = records;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEntityDto dto, CancellationToken ct)
        {
            var e = await _svc.CreateAsync(dto, ct);
            return Ok(e);
        }

        [HttpGet]
        public Task<List<EntityMeta>> List(CancellationToken ct) => _svc.ListAsync(ct);

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var e = await _svc.GetByIdAsync(id, ct);
            return e == null ? NotFound() : Ok(e);
        }

        // by slug
        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct)
        {
            var e = await _svc.GetBySlugAsync(slug, ct);
            return e == null ? NotFound() : Ok(e);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEntityDto dto, CancellationToken ct)
        {
            var e = await _svc.UpdateAsync(id, dto, ct);
            return Ok(e);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var ok = await _svc.DeleteAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpGet("{id:guid}/definition")]
        public async Task<IActionResult> Definition(Guid id, CancellationToken ct)
        {
            var entity = await _svc.GetByIdAsync(id, ct);
            if (entity == null) return NotFound();

            var fields = await _fields.ListAsync(id, ct);

            // ⭐ Collect all lookup fields
            var lookupEntityIds = fields
                .Where(f => f.DataType == "lookup" && f.LookupEntityId != null)
                .Select(f => f.LookupEntityId.Value)
                .ToList();

            var lookups = new Dictionary<Guid, List<object>>();

            // ⭐ Fetch minimal lookup data for each referenced entity
            foreach (var lookupId in lookupEntityIds)
            {
                var records = await _records.GetLookupListAsync(lookupId, ct);
                lookups[lookupId] = records;
            }

            return Ok(new
            {
                entity,
                fields,
                lookups
            });
        }

    }
}
