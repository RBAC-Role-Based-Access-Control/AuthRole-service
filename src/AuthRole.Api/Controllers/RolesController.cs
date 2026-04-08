using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthRole.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class RolesController(IRoleService roleService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = "RequireRoleView")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await roleService.GetRolesAsync();
        return Ok(roles);
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = "RequireRoleView")]
    public async Task<IActionResult> GetRole(long id)
    {
        var role = await roleService.GetRoleByIdAsync(id);
        if (role == null) return NotFound();
        return Ok(role);
    }

    [HttpPost]
    [Authorize(Policy = "RequireRoleManage")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
    {
        var role = await roleService.CreateRoleAsync(request);
        return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = "RequireRoleManage")]
    public async Task<IActionResult> UpdateRole(long id, [FromBody] UpdateRoleRequest request)
    {
        var success = await roleService.UpdateRoleAsync(id, request);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = "RequireRoleManage")]
    public async Task<IActionResult> DeleteRole(long id)
    {
        var success = await roleService.DeleteRoleAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("permissions")]
    [Authorize(Policy = "RequireRoleView")]
    public async Task<IActionResult> GetPermissions()
    {
        var permissions = await roleService.GetPermissionsAsync();
        return Ok(permissions);
    }
}
