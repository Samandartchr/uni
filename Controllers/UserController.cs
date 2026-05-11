using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Domain.User;
using Infrastructure.UserRepo;

namespace Controllers.UserController;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly FirebaseAuth _auth;
    private readonly UserRepo _userRepo;
    public UserController(FirebaseAuth auth, UserRepo userRepo)
    {
        _auth = auth;
        _userRepo = userRepo;
    }

    [HttpGet("getprofile")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetProfile()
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
            var user = await _userRepo.GetUserAsync(decodedToken.Uid);
            return Ok(user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpPost("updateprofile")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> UpdateProfile([FromBody] User userr)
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
            var user = await _userRepo.PostUserAsync(userr, decodedToken.Uid);
            return Ok(user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }
}