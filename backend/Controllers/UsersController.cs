using backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Authorize(Roles = "Принимающий")]
[Route("api/[controller]")]
public class UsersController(backend.Data.AppDbContext db) : ControllerBase
{
    [HttpGet("executors")]
    public async Task<IActionResult> GetExecutors()
    {
        var users = await db.Users.AsNoTracking()
            .Where(user => user.Role == "Исполнитель")
            .OrderBy(user => user.FullName)
            .Select(user => new { id = user.Id, fullName = user.FullName, email = user.Email })
            .ToListAsync();
        return Ok(users);
    }
}
