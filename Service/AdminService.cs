using BlogWebApp.Data;
using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Domain.Bislerium;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlogWebApp.Service
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IWebHostEnvironment _env;

        public AdminService(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _env = env;
        }

        public async Task<AdminStatsVm> GetDashboardStatsAsync()
        {
            return new AdminStatsVm
            {
                TotalUsers = await _context.Users.CountAsync(u => !u.IsDeleted),
                TotalBlogs = await _context.Blogs.CountAsync(b => !b.IsDeleted),
                TotalComments = await _context.Comments.CountAsync(c => !c.IsDeleted)
            };
        }

        public async Task<IEnumerable<UserVm>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Where(u => !u.IsDeleted)
                .ToListAsync();

            var userVms = new List<UserVm>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userVms.Add(new UserVm
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = roles.FirstOrDefault() ?? "N/A",
                    Address = user.Address,
                    Bio = user.Bio,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    IsDeleted = user.IsDeleted
                });
            }

            return userVms;
        }

        public async Task<bool> UpdateUserAsync(string userId, AdminUpdateUserVm updatedUser, IFormFile? profilePicture)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            // Update basic info
            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;
            user.UserName = updatedUser.Email; // sync username
            user.Bio = updatedUser.Bio;
            user.Address = updatedUser.Address;
            user.IsDeleted = updatedUser.IsDeleted;

            // Handle profile picture
            if (profilePicture != null && profilePicture.Length > 0)
            {
                var folderPath = Path.Combine(_env.WebRootPath, "Images", "ProfilePictures");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profilePicture.FileName)}";
                var filePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await profilePicture.CopyToAsync(stream);

                user.ProfilePictureUrl = $"/Images/ProfilePictures/{fileName}";
            }

            // Update role
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!string.IsNullOrEmpty(updatedUser.Role))
            {
                if (!await _roleManager.RoleExistsAsync(updatedUser.Role))
                    await _roleManager.CreateAsync(new IdentityRole(updatedUser.Role));

                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, updatedUser.Role);
            }

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsDeleted = true;
            await _userManager.UpdateAsync(user);

            return true;
        }

        public async Task<IEnumerable<RecentActivityVm>> GetRecentActivityAsync()
        {
            var activities = new List<RecentActivityVm>();

            // Recent Blogs
            var blogs = await _context.Blogs
                .Where(b => !b.IsDeleted)
                .OrderByDescending(b => b.CreatedDateTime)
                .Take(5)
                .Include(b => b.User)
                .ToListAsync();

            activities.AddRange(blogs.Select(b => new RecentActivityVm
            {
                Type = "Blog",
                Message = $"{b.User?.FullName ?? "Unknown"} posted a new blog: {b.Title}",
                CreatedDate = b.CreatedDateTime
            }));

            // Recent Comments
            var comments = await _context.Comments
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .Include(c => c.User)
                .Include(c => c.Blog)
                .ToListAsync();

            activities.AddRange(comments.Select(c => new RecentActivityVm
            {
                Type = "Comment",
                Message = $"{c.User?.FullName ?? "Unknown"} commented on {c.Blog?.Title}",
                CreatedDate = c.CreatedDate
            }));

            // Sort all activities together
            return activities.OrderByDescending(a => a.CreatedDate).Take(10);
        }

    }
}
