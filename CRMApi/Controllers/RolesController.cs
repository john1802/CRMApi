using CRMApi.Dto;
using CRMApi.IService;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _svc;

        public RolesController(IRoleService svc)
        {
            _svc = svc;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDto dto, CancellationToken ct)
            => Ok(await _svc.CreateAsync(dto, ct));

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
            => Ok(await _svc.ListAsync(ct));

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var role = await _svc.GetAsync(id, ct);
            return role == null ? NotFound() : Ok(role);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateRoleDto dto, CancellationToken ct)
            => Ok(await _svc.UpdateAsync(id, dto, ct));

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _svc.DeleteAsync(id, ct);
            return NoContent();
        }
    }

}
