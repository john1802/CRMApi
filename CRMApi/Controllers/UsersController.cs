using CRMApi.Dto;
using CRMApi.IService;
using Microsoft.AspNetCore.Mvc;

namespace CRMApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;

        public UsersController(IUserService svc)
        {
            _svc = svc;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto dto, CancellationToken ct)
            => Ok(await _svc.CreateAsync(dto, ct));

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
            => Ok(await _svc.ListAsync(ct));

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var user = await _svc.GetAsync(id, ct);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateUserDto dto, CancellationToken ct)
            => Ok(await _svc.UpdateAsync(id, dto, ct));

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, UpdateUserStatusDto dto, CancellationToken ct)
        {
            await _svc.UpdateStatusAsync(id, dto.IsActive, ct);
            return NoContent();
        }
    }
}
