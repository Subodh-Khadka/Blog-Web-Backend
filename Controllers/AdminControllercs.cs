using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
//[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var stats = await _adminService.GetDashboardStatsAsync();
        return Ok(new { success = true, data = stats });
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(new { success = true, data = users });
    }

    [HttpPost("update-user/{userId}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateUser(string userId, [FromForm] AdminUpdateUserVm updatedUser, IFormFile? profilePicture)
    {
        var result = await _adminService.UpdateUserAsync(userId, updatedUser, profilePicture);
        if (result)
            return Ok(new { success = true, message = "User updated successfully" });
        else
            return NotFound(new { success = false, message = "User not found" });
    }


    [HttpDelete("delete-user/{userId}")]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var result = await _adminService.DeleteUserAsync(userId);
        if (!result) return NotFound();
        return Ok(new { success = true, message = "User deleted successfully." });
    }

    [HttpGet("recent-activity")]
    public async Task<IActionResult> GetRecentActivity()
    {
        var data = await _adminService.GetRecentActivityAsync();
        return Ok(new { success = true, data });
    }


}
