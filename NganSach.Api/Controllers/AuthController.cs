using Microsoft.AspNetCore.Mvc;
using NganSach.Core.DTOs.Auth;
using NganSach.Core.Interfaces.Usecases;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // ==========================================
    // POST: api/auth/login
    // ==========================================
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest model)
    {
        if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            return BadRequest("Vui lòng nhập đầy đủ username và password.");

        var result = await _authService.LoginAsync(model.Username, model.Password);

        if (result == null)
            return Unauthorized("Sai tên đăng nhập hoặc mật khẩu.");

        return Ok(result);
    }
}
