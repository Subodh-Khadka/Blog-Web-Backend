using BlogWebApp.ViewModels;

namespace BlogWebApp.IService
{
    public interface IAdminService
    {
        Task<AdminStatsVm> GetDashboardStatsAsync();
        Task<IEnumerable<UserVm>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(string userId, AdminUpdateUserVm updatedUser, IFormFile profilePicture);
        Task<bool> DeleteUserAsync(string userId);
        Task<IEnumerable<RecentActivityVm>> GetRecentActivityAsync();


    }
}
