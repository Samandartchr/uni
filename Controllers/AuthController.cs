using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Domain.User;
using Infrastructure.UserRepo;

namespace Controllers.AuthController;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly FirebaseAuth _auth;
    private readonly UserRepo _userRepo;
    public AuthController(FirebaseAuth auth, UserRepo userRepo)
    {
        _auth = auth;
        _userRepo = userRepo;
    }

    [HttpPost("register")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Register([FromBody] UserRegister reg)
    {
        try
        {
            var authHeader = HttpContext.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Unauthorized(new { Message = "Authorization header is missing or invalid" });
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var decodedToken = await _auth.VerifyIdTokenAsync(token);
            bool succes = await _userRepo.CreateUserAsync(reg, decodedToken.Uid);
            return Ok(new { userId = decodedToken.Uid });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserRegister login)
    {
        try
        {
            var authHeader = HttpContext.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Unauthorized(new { Message = "Authorization header is missing or invalid" });
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();
            var decodedToken = await _auth.VerifyIdTokenAsync(token);
            return Ok(new { userId = decodedToken.Uid });
        }
        catch (FirebaseAuthException ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }
}