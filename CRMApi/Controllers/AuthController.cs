using CRMApi.Dto;
using CRMApi.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _token;

        public AuthController(AppDbContext db, TokenService token)
        {
            _db = db;
            _token = token;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // tenant must come from header
            var tenantHeader = HttpContext.Request.Headers["X-Tenant-Id"].ToString();
            if (string.IsNullOrEmpty(tenantHeader))
                return BadRequest("X-Tenant-Id header missing");

            if (!Guid.TryParse(tenantHeader, out Guid tenantId))
                return BadRequest("Invalid TenantId");

            // find user inside tenant
            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == dto.Email.ToLower() &&
                u.TenantId == tenantId);

            if (user == null)
                return Unauthorized("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _token.GenerateToken(user);

            return Ok(new { token });
        }
    }
}
