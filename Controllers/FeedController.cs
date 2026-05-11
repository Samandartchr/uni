using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Domain.User;
using Domain.Post;
using Infrastructure.PostRepo;

namespace Controllers.FeedController;

[ApiController]
[Route("api/[controller]")]
public class FeedController : ControllerBase
{
    private readonly FirebaseAuth _auth;
    private readonly PostRepo _postRepo;
    public FeedController(FirebaseAuth auth, PostRepo postRepo)
    {
        _auth = auth;
        _postRepo = postRepo;
    }

    [HttpGet("getposts")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetPosts([FromQuery] int limit)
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
            var posts = await _postRepo.GetPostsAsync(limit);
            return Ok(posts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpPost("addpost")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> AddPost([FromBody] Post post)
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
            // Here you would add the logic to save the post to the database
            await _postRepo.AddPostAsync(post, decodedToken.Uid);
            return Ok(new { message = "Post added successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpPost("likepost")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> LikePost([FromBody] Like like)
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
            // Here you would add the logic to save the like to the database
            await _postRepo.LikePostAsync(like, decodedToken.Uid);
            return Ok(new { message = "Post liked successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpGet("getcomments")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetComments([FromQuery] string postId)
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
            // Here you would add the logic to retrieve comments for the specified post from the database
            var comments = await _postRepo.GetCommentsAsync(postId);
            return Ok(comments);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpPost("addcomment")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> AddComment([FromBody] Comment comment)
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
            // Here you would add the logic to save the comment to the database
            await _postRepo.AddCommentAsync(comment, decodedToken.Uid);
            return Ok(comment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpGet("getmyposts")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetMyPosts()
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
            // Here you would add the logic to retrieve posts for the authenticated user from the database
            var posts = await _postRepo.GetMyPostsAsync(decodedToken.Uid);
            return Ok(posts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }

    [HttpGet("getlikedposts")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> GetLikedPosts()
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
            // Here you would add the logic to retrieve posts liked by the authenticated user from the database
            var posts = await _postRepo.GetLikedPostsAsync(decodedToken.Uid);
            return Ok(posts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.StackTrace });
        }
    }
}