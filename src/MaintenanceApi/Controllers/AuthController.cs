using MaintenanceApi.Dtos;
using MaintenanceApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokens;
    private readonly IConfiguration _config;

    public AuthController(TokenService tokens, IConfiguration config)
    {
        _tokens = tokens;
        _config = config;
    }

    /// <summary>
    /// Demo login: checks credentials against DemoUser:* configuration
    /// (set via environment / user-secrets, never committed). Replace with
    /// ASP.NET Core Identity or an external identity provider in production.
    /// </summary>
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var demoEmail = _config["DemoUser:Email"];
        var demoPassword = _config["DemoUser:Password"];
        if (string.IsNullOrEmpty(demoEmail) || string.IsNullOrEmpty(demoPassword))
            return StatusCode(StatusCodes.Status501NotImplemented,
                new { error = "Demo login is not configured. Set DemoUser__Email / DemoUser__Password." });
        if (!string.Equals(request.Email, demoEmail, StringComparison.OrdinalIgnoreCase)
            || request.Password != demoPassword)
            return Unauthorized(new { error = "Invalid email or password." });
        var (token, expires) = _tokens.CreateToken(request.Email, "Manager");
        return Ok(new LoginResponse(token, expires));
    }
}
