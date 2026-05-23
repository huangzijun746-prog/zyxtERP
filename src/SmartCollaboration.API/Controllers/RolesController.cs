using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly AppDbContext _db;

    public RolesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult> GetList()
    {
        var roles = await _db.Roles
            .Select(r => new RoleInfo { Id = r.Id, Name = r.Name, Code = r.Code })
            .ToListAsync();

        return Ok(SmartCollaboration.Application.DTOs.Response.ApiResponse<List<RoleInfo>>.Ok(roles));
    }
}
