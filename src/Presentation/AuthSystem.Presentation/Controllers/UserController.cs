using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet("admin-area")]
    public IActionResult AdminOnly()
    {
        return Ok("Welcome Admin!");
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult Profile()
    {
        var userId = User.FindFirst("nameid")?.Value;
        return Ok($"Your user ID is {userId}");
    }
}
