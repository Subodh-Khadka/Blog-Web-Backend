using BlogWebApp.ViewModels;
using Domain.Bislerium;

namespace BlogWebApp.IService
{
    public interface IBlogService
    {
        Task<Blog> AddBlogAsync(Blog blog, IFormFile image);
        Task<PaginatedResponse<Blog>> GetAllBlogsAsync(int pageNumber, int pageSize);
        Task<Blog> GetBlogByIdAsync(Guid id);
        Task<Blog> UpdateBlogAsync(Guid blogId, Blog blog, IFormFile image);
        Task<bool> DeleteBlogAsync(Guid id);
        Task<IEnumerable<Blog>> GetBlogsByUserIdAsync(string userId);
    }
}
